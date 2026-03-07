namespace CaloriesAPI.Model.DTO.Request
{
    public class AddFoodReq
    {
        public string Name { get; set; } = string.Empty;
        public decimal Calories { get; set; }
        public decimal Protein { get; set; }
        public decimal Fat { get; set; }
        public decimal Carbs { get; set; }

    }
}
