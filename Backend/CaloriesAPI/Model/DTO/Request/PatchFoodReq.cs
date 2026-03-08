namespace CaloriesAPI.Model.DTO.Request
{
    public class PatchFoodReq
    {
        public string? Name { get; set; }
        public decimal? Calories { get; set; }
        public decimal? Protein { get; set; }
        public decimal? Fat { get; set; }
        public decimal? Carbs { get; set; }
    }

}
