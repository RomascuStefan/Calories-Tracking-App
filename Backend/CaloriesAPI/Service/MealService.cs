using CaloriesAPI.DAO;
using CaloriesAPI.Exceptions;
using CaloriesAPI.Model.DTO;
using CaloriesAPI.Model.DTO.Request;
using CaloriesAPI.Model.DTO.Response;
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

        public async Task<MealDTO> CreateMealForUsername(string username, CreateMealReqBody request)
        {
            var items = request.Items;

            if(request.Items == null || request.Items.Count == 0)
                throw new AppException("Lista de alimente pentru meal nu poate sa fie goala", 400);

            foreach (var item in request.Items)
            {
                if (item.FoodId <= 0)
                    throw new AppException("FoodId invalid", 400);

                if (item.Qnty <= 0)
                    throw new AppException("Cantitatea trebuie sa fie mai mare de 0", 400);
            }

            if (request.Name != null && string.IsNullOrWhiteSpace(request.Name))
                throw new AppException("Numele meal-ului nu poate fi gol", 400);

            var meal = await _mealDAO.CreateMealForUsername(username, request.Name, request.Items);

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

        public async Task<MealDTO> PatchMealForUsername(string username, int mealId, CreateMealReqBody request)
        {
            var items = request.Items;

            if (request.Items == null || request.Items.Count == 0)
                throw new AppException("Body-ul pentru patch nu poate fi gol", 400);

            foreach (var item in request.Items)
            {
                if (item.Qnty < 0)
                    throw new AppException("Cantitatea nu poate fi negativa", 400);
            }

            if (request.Name != null && string.IsNullOrWhiteSpace(request.Name))
                throw new AppException("Numele meal-ului nu poate fi gol", 400);

            var patchedMeal = await _mealDAO.PatchMealForUsername(username, mealId, request.Name, request.Items);

            return MealMapper.ToDTO(patchedMeal);
        }


        public async Task DeleteMealForUsername(string username, int mealId)
        {
            await _mealDAO.DeleteMealForUsername(username, mealId);
        }

        public async Task<List<SummaryResp>> GetSummary(string username, string? from, string? to)
        {
            if (!string.IsNullOrWhiteSpace(from))
            {
                var normalizedFrom = from.Trim().Trim('"');

                var parsedFromOk = DateTime.TryParseExact(
                    normalizedFrom,
                    "dd.MM.yyyy",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out var parsedFrom
                );

                if (!parsedFromOk)
                    throw new AppException("Parametrul from trebuie sa fie in formatul DD.MM.YYYY", 400);

                DateTime parsedTo;

                if (string.IsNullOrWhiteSpace(to))
                {
                    parsedTo = DateTime.UtcNow.Date;
                }
                else
                {
                    var normalizedTo = to.Trim().Trim('"');

                    var parsedToOk = DateTime.TryParseExact(
                        normalizedTo,
                        "dd.MM.yyyy",
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out parsedTo
                    );

                    if (!parsedToOk)
                        throw new AppException("Parametrul to trebuie sa fie in formatul DD.MM.YYYY", 400);
                }

                var startDate = DateOnly.FromDateTime(parsedFrom.Date);
                var stopDate = DateOnly.FromDateTime(parsedTo.Date);

                if (startDate > stopDate || stopDate > DateOnly.FromDateTime(DateTime.UtcNow))
                    throw new AppException("Interval invalid", 400);

                return await _mealDAO.GetSummaryForInterval(username, startDate, stopDate);
            }

            var todaySummary = await _mealDAO.GetSummaryForToday(username);
            return new List<SummaryResp> { todaySummary };
        }


    }


}


