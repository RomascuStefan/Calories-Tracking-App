using CaloriesAPI.DAO;
using CaloriesAPI.Model.DTO;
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
    }
}
