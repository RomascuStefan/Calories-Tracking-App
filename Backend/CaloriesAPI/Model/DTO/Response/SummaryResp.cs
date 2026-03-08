namespace CaloriesAPI.Model.DTO.Response
{
    public class SummaryResp
    {
        public string Day { get; set; } = string.Empty;

        public decimal Kcal { get; set; }

        public decimal Protein { get; set; }

        public decimal Fat { get; set; }

        public decimal Carbs { get; set; }

        public int Meals { get; set; }
    }
}