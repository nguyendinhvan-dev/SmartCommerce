namespace SmartCommerce.Domain.Interfaces;

public interface IJwtService
{
    string GenerateToken(int userId, string email, string role);
    string GenerateRefreshToken();
    bool ValidateToken(string token);
}
