namespace DigiCard.DTOs.Auth
{
    public class LoginResponse
    {
        public string Token { get; set; }
        public string Email { get; set; }
        public string UserName { get; set; }
        public string Role { get; set; }  // ← Add this
        public DateTime ExpiresAt { get; set; }
    }
}