namespace CaloriesAPI.Model.Entity
{
    public class Food
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Calories { get; set; }
        public decimal Protein { get; set; }
        public decimal Fat { get; set; }
        public decimal Carbs { get; set; }
        public bool IsFavourite { get; set; } = false;

        public User? User { get; set; }
        public List<MealItem> MealItems { get; set; } = new();
    }
}
