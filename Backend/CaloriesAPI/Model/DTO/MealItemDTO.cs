namespace CaloriesAPI.Model.DTO
{
    public class MealItemDTO
    {
        public int FoodId { get; set; }
        public string FoodName { get; set; } = string.Empty;
        public decimal QuantityGrams { get; set; }
    }

}
