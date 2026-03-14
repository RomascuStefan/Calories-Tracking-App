using CaloriesAPI.Data;
using CaloriesAPI.Exceptions;
using CaloriesAPI.Model.DTO.Request;
using CaloriesAPI.Model.DTO.Response;
using CaloriesAPI.Model.Entity;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace CaloriesAPI.DAO
{
    public class MealDAO
    {
        private readonly AppDbContext _context;

        public MealDAO(AppDbContext context)
        {
            _context = context;
        }


        public async Task<Meal> CreateMealForUsername(string username, string? mealName, List<CreateMealReq> items)
        {
            var user = await GetUser(username);

            var requestedFoodIds = items.Select(i => i.FoodId).Distinct().ToList();
            var foods = await _context.Foods
                .Where(f => f.UserId == user.Id && requestedFoodIds.Contains(f.Id))
                .ToListAsync();

            if (foods.Count != requestedFoodIds.Count)
                throw new AppException("Unul sau mai multe alimente nu exista pentru utilizator", 400);

            if (string.IsNullOrWhiteSpace(mealName))
                throw new AppException("Numele meal-ului este obligatoriu", 400);


            var meal = new Meal
            {
                UserId = user.Id,
                Name = mealName.Trim(),
                CreatedAt = DateTime.UtcNow
            };


            _context.Meals.Add(meal);
            await _context.SaveChangesAsync();

            var mealItems = items.Select(i => new MealItem
            {
                MealId = meal.Id,
                FoodId = i.FoodId,
                QuantityGrams = i.Qnty
            }).ToList();

            _context.MealItems.AddRange(mealItems);
            await _context.SaveChangesAsync();

            return await _context.Meals
                .Include(m => m.MealItems)
                .ThenInclude(mi => mi.Food)
                .FirstAsync(m => m.Id == meal.Id);
        }

        public async Task<List<Meal>> GetMealsForUsername(string username, DateTime? startDate, DateTime? endDate)
        {
            var user = await GetUser(username);

            var query = _context.Meals
                .Where(m => m.UserId == user.Id)
                .Include(m => m.MealItems)
                .ThenInclude(mi => mi.Food)
                .AsQueryable();

            if (startDate.HasValue && endDate.HasValue)
            {
                query = query.Where(m => m.CreatedAt >= startDate.Value && m.CreatedAt < endDate.Value);
            }

            return await query
                .OrderByDescending(m => m.CreatedAt)
                .ToListAsync();
        }

        public async Task<Meal> PatchMealForUsername(string username, int mealId, string? mealName, List<CreateMealReq> items)
        {
            var user = await GetUser(username);

            var meal = await _context.Meals
                .Include(m => m.MealItems)
                .FirstOrDefaultAsync(m => m.Id == mealId && m.UserId == user.Id);

            if (meal == null)
                throw new AppException("Meal inexistent", 404);

            if (!string.IsNullOrWhiteSpace(mealName))
                meal.Name = mealName.Trim();


            var foodIdsToValidate = items
                .Select(i => i.FoodId)
                .Distinct()
                .ToList();

            if (foodIdsToValidate.Count > 0)
            {
                var foodsCount = await _context.Foods
                    .Where(f => f.UserId == user.Id && foodIdsToValidate.Contains(f.Id))
                    .CountAsync();

                if (foodsCount != foodIdsToValidate.Count)
                    throw new AppException("Unul sau mai multe alimente nu exista pentru utilizator", 400);
            }

            foreach (var item in items)
            {
                var existingMealItem = meal.MealItems.FirstOrDefault(mi => mi.FoodId == item.FoodId);

                if (existingMealItem != null)
                {
                    if (item.Qnty == 0)
                    {
                        _context.MealItems.Remove(existingMealItem);
                    }
                    else
                    {
                        existingMealItem.QuantityGrams = item.Qnty;
                    }
                }
                else
                {
                    if (item.Qnty != 0)
                    {
                        _context.MealItems.Add(new MealItem
                        {
                            MealId = meal.Id,
                            FoodId = item.FoodId,
                            QuantityGrams = item.Qnty
                        });
                    }
                    else
                    {
                        throw new AppException("Nu poti adauga un aliment fara cantitate", 400);
                    }
                }
            }

            await _context.SaveChangesAsync();

            return await _context.Meals
                .Include(m => m.MealItems)
                .ThenInclude(mi => mi.Food)
                .FirstAsync(m => m.Id == meal.Id);
        }


        public async Task DeleteMealForUsername(string username, int mealId)
        {
            var user = await GetUser(username);

            var meal = await _context.Meals.FirstOrDefaultAsync(m => m.Id == mealId && m.UserId == user.Id);
            if (meal == null)
                throw new AppException("Meal inexistent", 404);

            _context.Meals.Remove(meal);
            await _context.SaveChangesAsync();
        }
        public async Task<SummaryResp> GetSummaryForToday(string username)
        {
            var user = await GetUser(username);

            var todayStart = DateTime.UtcNow.Date;
            var tomorrowStart = todayStart.AddDays(1);

            var meals = await _context.Meals
                .Where(m =>
                    m.UserId == user.Id &&
                    m.CreatedAt >= todayStart &&
                    m.CreatedAt < tomorrowStart)
                .Include(m => m.MealItems)
                .ThenInclude(mi => mi.Food)
                .ToListAsync();

            var mealItems = meals.SelectMany(m => m.MealItems);

            return new SummaryResp
            {
                Day = todayStart.ToString("dd.MM.yyyy"),
                Kcal = mealItems.Sum(mi => mi.Food.Calories * mi.QuantityGrams / 100),
                Protein = mealItems.Sum(mi => mi.Food.Protein * mi.QuantityGrams / 100),
                Fat = mealItems.Sum(mi => mi.Food.Fat * mi.QuantityGrams / 100),
                Carbs = mealItems.Sum(mi => mi.Food.Carbs * mi.QuantityGrams / 100),
                Meals = meals.Count
            };
        }

        public async Task<List<SummaryResp>> GetSummaryForInterval(string username, DateOnly startDate, DateOnly stopDate)
        {
            var user = await GetUser(username);

            var startDateTime = DateTime.SpecifyKind(startDate.ToDateTime(TimeOnly.MinValue), DateTimeKind.Utc);
            var stopExclusive = DateTime.SpecifyKind(stopDate.AddDays(1).ToDateTime(TimeOnly.MinValue), DateTimeKind.Utc);

            var meals = await _context.Meals
                .Where(m =>
                    m.UserId == user.Id &&
                    m.CreatedAt >= startDateTime &&
                    m.CreatedAt < stopExclusive)
                .Include(m => m.MealItems)
                .ThenInclude(mi => mi.Food)
                .ToListAsync();

            var summariesFromDb = meals
                .GroupBy(m => DateOnly.FromDateTime(m.CreatedAt))
                .ToDictionary(
                    group => group.Key,
                    group =>
                    {
                        var mealItems = group.SelectMany(m => m.MealItems);

                        return new SummaryResp
                        {
                            Day = group.Key.ToString("dd.MM.yyyy"),
                            Kcal = mealItems.Sum(mi => mi.Food.Calories * mi.QuantityGrams / 100),
                            Protein = mealItems.Sum(mi => mi.Food.Protein * mi.QuantityGrams / 100),
                            Fat = mealItems.Sum(mi => mi.Food.Fat * mi.QuantityGrams / 100),
                            Carbs = mealItems.Sum(mi => mi.Food.Carbs * mi.QuantityGrams / 100),
                            Meals = group.Count()
                        };
                    });

            var result = new List<SummaryResp>();

            for (var day = startDate; day <= stopDate; day = day.AddDays(1))
            {
                if (summariesFromDb.TryGetValue(day, out var summary))
                {
                    result.Add(summary);
                }
                else
                {
                    result.Add(new SummaryResp
                    {
                        Day = day.ToString("dd.MM.yyyy"),
                        Kcal = 0,
                        Protein = 0,
                        Fat = 0,
                        Carbs = 0,
                        Meals = 0
                    });
                }
            }

            return result;
        }

        private async Task<User> GetUser(string username)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
            if (user == null)
                throw new AppException("Utilizator inexistent", 404);

            return user;
        }


    }



}

