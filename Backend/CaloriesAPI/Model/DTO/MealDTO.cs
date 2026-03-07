namespace CaloriesAPI.Model.DTO
{
    public class MealDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public List<MealItemDTO> Items { get; set; } = new();
    }

}
