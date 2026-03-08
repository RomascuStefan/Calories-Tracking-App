using CaloriesAPI.Model.DTO;
using CaloriesAPI.Model.Entity;

namespace CaloriesAPI.Model.Mapper
{
    public static class FoodMapper
    {
        public static FoodDTO ToDTO(Food food)
        {
            FoodDTO foodDTO = new FoodDTO();

            foodDTO.Id = food.Id;
            foodDTO.Carbs = food.Carbs;
            foodDTO.Calories = food.Calories;
            foodDTO.Name = food.Name;
            foodDTO.Protein = food.Protein;
            foodDTO.Fat = food.Fat;
            foodDTO.IsFavourite = food.IsFavourite;

            return foodDTO;
        }

        public static List<FoodDTO> ListToDTO(List<Food> foodList)
        {
            List<FoodDTO> foodDTOList = new List<FoodDTO>();

            foreach (Food food in foodList)
            {
                foodDTOList.Add(ToDTO(food));
            }

            return foodDTOList;
        }
    }
}
