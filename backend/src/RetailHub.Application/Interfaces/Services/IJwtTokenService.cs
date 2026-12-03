namespace RetailHub.Application.Interfaces.Services;

public interface IJwtTokenService
{
    string GenerateAccessToken(
        long userId,
        string email,
        IEnumerable<string> roles);
}