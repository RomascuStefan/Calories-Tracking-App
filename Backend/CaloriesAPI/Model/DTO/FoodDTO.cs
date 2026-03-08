namespace CaloriesAPI.Model.DTO
{
    public class FoodDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Calories { get; set; }
        public decimal Protein { get; set; }
        public decimal Fat { get; set; }
        public decimal Carbs { get; set; }
        public bool IsFavourite { get; set; }
    }
}
