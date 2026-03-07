using CaloriesAPI.Model.DTO;
using CaloriesAPI.Model.Entity;

namespace CaloriesAPI.Model.Mapper
{
    public static class MealMapper
    {
        public static MealDTO ToDTO(Meal meal)
        {
            return new MealDTO
            {
                Id = meal.Id,
                Name = meal.Name,
                CreatedAt = meal.CreatedAt,
                Items = meal.MealItems.Select(mi => new MealItemDTO
                {
                    FoodId = mi.FoodId,
                    FoodName = mi.Food?.Name ?? string.Empty,
                    QuantityGrams = mi.QuantityGrams
                }).ToList()
            };
        }
    }

}
