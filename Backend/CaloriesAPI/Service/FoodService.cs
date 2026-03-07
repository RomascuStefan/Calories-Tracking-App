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
    }


}

