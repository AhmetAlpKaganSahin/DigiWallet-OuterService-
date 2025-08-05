namespace DigiCard.Services.Interfaces
{
    public interface IJwtTokenGenerator
    {
        string GenerateToken(string userId, string email, string username, string role);  // ← Add role parameter
    }
}