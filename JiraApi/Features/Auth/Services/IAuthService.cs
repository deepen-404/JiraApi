namespace JiraApi.Features.Auth.Services;

public interface IAuthService
{
    Task<(bool Success, string Token, string Message)> RegisterAsync(string email, string password, string firstName,
        string lastName);

    Task<(bool Success, string Token, string Message)> LoginAsync(string email, string password);
}