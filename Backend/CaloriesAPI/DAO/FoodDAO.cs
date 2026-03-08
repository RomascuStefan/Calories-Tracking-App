using CaloriesAPI.Data;
using CaloriesAPI.Exceptions;
using CaloriesAPI.Model.DTO.Request;
using CaloriesAPI.Model.Entity;
using Microsoft.EntityFrameworkCore;

namespace CaloriesAPI.DAO
{
    public class FoodDAO
    {
        private readonly AppDbContext _context;

        public FoodDAO(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Food>?> getFoodByUsername(string username)
        {
            return await _context.Foods
                .Include(f => f.User)
                .Where(f => f.User.Username == username)
                .ToListAsync();
        }

        public async Task<Food> AddFoodForUsername(string username, AddFoodReq request)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username);

            if (user == null)
                throw new AppException("Utilizator inexistent", 404);

            var food = new Food
            {
                UserId = user.Id,
                Name = request.Name.Trim(),
                Calories = request.Calories,
                Protein = request.Protein,
                Fat = request.Fat,
                Carbs = request.Carbs,
                IsFavourite = false
            };

            _context.Foods.Add(food);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                throw new AppException("Acest aliment exista deja", 400);
            }

            return food;
        }

        public async Task<Food> PatchFoodForUsername(string username, int foodId, PatchFoodReq request)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
            if (user == null)
                throw new AppException("Utilizator inexistent", 404);

            var food = await _context.Foods.FirstOrDefaultAsync(f => f.Id == foodId && f.UserId == user.Id);
            if (food == null)
                throw new AppException("Aliment inexistent", 404);

            if (request.Name != null)
                food.Name = request.Name;

            if (request.Calories.HasValue)
                food.Calories = request.Calories.Value;

            if (request.Protein.HasValue)
                food.Protein = request.Protein.Value;

            if (request.Fat.HasValue)
                food.Fat = request.Fat.Value;

            if (request.Carbs.HasValue)
                food.Carbs = request.Carbs.Value;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                throw new AppException("Acest aliment exista deja", 400);
            }

            return food;
        }

        public async Task DeleteFoodForUsername(string username, int foodId)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
            if (user == null)
                throw new AppException("Utilizator inexistent", 404);

            var food = await _context.Foods.FirstOrDefaultAsync(f => f.Id == foodId && f.UserId == user.Id);
            if (food == null)
                throw new AppException("Aliment inexistent", 404);

            _context.Foods.Remove(food);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                throw new AppException("Alimentul nu poate fi sters deoarece este folosit in meal-uri", 409);
            }
        }

        public async Task<Food> SetFoodFavouriteForUsername(string username, int foodId)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
            if (user == null)
                throw new AppException("Utilizator inexistent", 404);

            var food = await _context.Foods.FirstOrDefaultAsync(f => f.Id == foodId && f.UserId == user.Id);
            if (food == null)
                throw new AppException("Aliment inexistent", 404);

            food.IsFavourite = !food.IsFavourite;
            await _context.SaveChangesAsync();

            return food;
        }




    }
}
