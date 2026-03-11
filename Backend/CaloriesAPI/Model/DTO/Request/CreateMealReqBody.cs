namespace CaloriesAPI.Model.DTO.Request
{
    public class CreateMealReqBody
    {
        public string? Name { get; set; }
        public List<CreateMealReq> Items { get; set; } = new();

    }
}
