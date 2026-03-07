namespace CaloriesAPI.Model.Entity
{
    public class MealItem
    {
        public int Id { get; set; }
        public int MealId { get; set; }
        public int FoodId { get; set; }

        public decimal QuantityGrams { get; set; }

        public Meal? Meal { get; set; }
        public Food? Food { get; set; }
    }
}
