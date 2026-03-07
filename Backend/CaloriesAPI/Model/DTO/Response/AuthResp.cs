namespace CaloriesAPI.Model.DTO.Response
{
    public class AuthResp
    {
        public string Token { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }
    }
}
