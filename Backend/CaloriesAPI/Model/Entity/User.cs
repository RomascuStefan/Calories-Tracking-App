namespace CaloriesAPI.Model.Entity
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;

        public List<Food> Foods { get; set; } = new();
        public List<Meal> Meals { get; set; } = new();
    }
}
