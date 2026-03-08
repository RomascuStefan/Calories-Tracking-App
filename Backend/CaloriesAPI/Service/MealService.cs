using CaloriesAPI.DAO;
using CaloriesAPI.Exceptions;
using CaloriesAPI.Model.DTO;
using CaloriesAPI.Model.DTO.Request;
using CaloriesAPI.Model.Mapper;
using System.Globalization;

namespace CaloriesAPI.Service
{
    public class MealService
    {
        private readonly MealDAO _mealDAO;

        public MealService(MealDAO mealDAO)
        {
            _mealDAO = mealDAO;
        }

        public async Task<MealDTO> CreateMealForUsername(string username, List<CreateMealReq> items)
        {
            if (items == null || items.Count == 0)
                throw new AppException("Lista de alimente pentru meal nu poate sa fie goala", 400);

            foreach (var item in items)
            {
                if (item.FoodId <= 0)
                    throw new AppException("FoodId invalid", 400);

                if (item.Qnty <= 0)
                    throw new AppException("Cantitatea trebuie sa fie mai mare de 0", 400);
            }

            var meal = await _mealDAO.CreateMealForUsername(username, items);
            return MealMapper.ToDTO(meal);
        }


        public async Task<List<MealDTO>> GetMealsForUsername(string username, string? date)
        {
            DateTime? startDate = null;
            DateTime? endDate = null;

            if (!string.IsNullOrWhiteSpace(date))
            {
                var normalizedDate = date.Trim().Trim('"');

                var parsedOk = DateTime.TryParseExact(
                    normalizedDate,
                    "dd.MM.yyyy",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out var parsedDate
                );

                if (!parsedOk)
                    throw new AppException("Parametrul date trebuie sa fie in formatul DD.MM.YYYY", 400);

                startDate = DateTime.SpecifyKind(parsedDate.Date, DateTimeKind.Utc);
                endDate = startDate.Value.AddDays(1);
            }

            var meals = await _mealDAO.GetMealsForUsername(username, startDate, endDate);
            return meals.Select(MealMapper.ToDTO).ToList();
        }

        public async Task<MealDTO> PatchMealForUsername(string username, int mealId, List<CreateMealReq> items)
        {
            if (items == null || items.Count == 0)
                throw new AppException("Body-ul pentru patch nu poate fi gol", 400);

            foreach (var item in items)
            {
                if (item.Qnty < 0)
                    throw new AppException("Cantitatea nu poate fi negativa", 400);
            }

            var patchedMeal = await _mealDAO.PatchMealForUsername(username, mealId, items);
            return MealMapper.ToDTO(patchedMeal);
        }


        public async Task DeleteMealForUsername(string username, int mealId)
        {
            await _mealDAO.DeleteMealForUsername(username, mealId);
        }



    }

}
