using FluentValidation;
using JiraApi.Features.Auth.Services;

namespace JiraApi.Features.Auth;

public static class Login
{
    public static async Task<IResult> HandleAsync(
        Command command,
        IAuthService authService,
        IValidator<Command> validator)
    {
        var validationResult = await validator.ValidateAsync(command);
        if (!validationResult.IsValid) return Results.BadRequest(validationResult.Errors);

        var (success, token, message) = await authService.LoginAsync(
            command.Email,
            command.Password);

        if (!success) return Results.Unauthorized();

        return Results.Ok(new { token, message });
    }

    public record Command(string Email, string Password);

    public class Validator : AbstractValidator<Command>
    {
        public Validator()
        {
            RuleFor(x => x.Email).NotEmpty().EmailAddress();
            RuleFor(x => x.Password).NotEmpty();
        }
    }
}