using CaloriesAPI.DAO;
using CaloriesAPI.Exceptions;
using CaloriesAPI.Model.DTO;
using CaloriesAPI.Model.DTO.Request;
using CaloriesAPI.Model.Entity;
using CaloriesAPI.Model.Mapper;

namespace CaloriesAPI.Service
{
    public class FoodService
    {
        private readonly FoodDAO _foodDAO;

        public FoodService(FoodDAO foodDAO)
        {
            _foodDAO = foodDAO;
        }

        public async Task<List<FoodDTO>> getFoodByUsername(string username)
        {
            List<Food> foodList = await _foodDAO.getFoodByUsername(username);

            return FoodMapper.ListToDTO(foodList);
        }

        public async Task<FoodDTO> AddFoodForUsername(string username, AddFoodReq request)
        {
            var name = request.Name.Trim();

            if (string.IsNullOrWhiteSpace(name))
                throw new AppException("Numele alimentului este obligatoriu", 400);

            if (request.Calories < 0 || request.Protein < 0 || request.Fat < 0 || request.Carbs < 0)
                throw new AppException("Valorile nutritionale nu pot fi negative", 400);

            request.Name = name;

            var addedFood = await _foodDAO.AddFoodForUsername(username, request);
            return FoodMapper.ToDTO(addedFood);
        }

        public async Task<FoodDTO> PatchFoodForUsername(string username, int foodId, PatchFoodReq request)
        {
            var hasAnyField = request.Name != null
                              || request.Calories.HasValue
                              || request.Protein.HasValue
                              || request.Fat.HasValue
                              || request.Carbs.HasValue;

            if (!hasAnyField)
                throw new AppException("Body-ul nu poate sa fie gol", 400);

            if (request.Name != null)
            {
                request.Name = request.Name.Trim();
                if (string.IsNullOrWhiteSpace(request.Name))
                    throw new AppException("Numele alimentului nu poate sa lipseasca", 400);
            }

            if (request.Calories.HasValue && request.Calories.Value < 0)
                throw new AppException("Calories nu poate fi negativ", 400);

            if (request.Protein.HasValue && request.Protein.Value < 0)
                throw new AppException("Protein nu poate fi negativ", 400);

            if (request.Fat.HasValue && request.Fat.Value < 0)
                throw new AppException("Fat nu poate fi negativ", 400);

            if (request.Carbs.HasValue && request.Carbs.Value < 0)
                throw new AppException("Carbs nu poate fi negativ", 400);

            var updatedFood = await _foodDAO.PatchFoodForUsername(username, foodId, request);
            return FoodMapper.ToDTO(updatedFood);
        }

        public async Task DeleteFoodForUsername(string username, int foodId)
        {
            await _foodDAO.DeleteFoodForUsername(username, foodId);
        }

        public async Task<FoodDTO> SetFoodFavouriteForUsername(string username, int foodId)
        {
            var updatedFood = await _foodDAO.SetFoodFavouriteForUsername(username, foodId);
            return FoodMapper.ToDTO(updatedFood);
        }


    }


}

