namespace CaloriesAPI.Model.Entity
{
    public class Meal
    {
        public int Id { get; set; }
        public int UserId { get; set; }

        public string Name { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }

        public User? User { get; set; }
        public List<MealItem> MealItems { get; set; } = new();
    }
}
