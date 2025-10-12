using FluentValidation;
using JiraApi.Features.Auth.Services;

namespace JiraApi.Features.Auth;

public static class Register
{
    public static async Task<IResult> HandleAsync(
        Command command,
        IAuthService authService,
        IValidator<Command> validator)
    {
        var validationResult = await validator.ValidateAsync(command);
        if (!validationResult.IsValid) return Results.BadRequest(validationResult.Errors);

        var (success, token, message) = await authService.RegisterAsync(
            command.Email,
            command.Password,
            command.FirstName,
            command.LastName);

        if (!success) return Results.BadRequest(new { message });

        return Results.Ok(new { token, message });
    }

    public record Command(string Email, string Password, string FirstName, string LastName);

    public class Validator : AbstractValidator<Command>
    {
        public Validator()
        {
            RuleFor(x => x.Email).NotEmpty().EmailAddress();
            RuleFor(x => x.Password).NotEmpty().MinimumLength(6);
            RuleFor(x => x.FirstName).NotEmpty().MaximumLength(50);
            RuleFor(x => x.LastName).NotEmpty().MaximumLength(50);
        }
    }
}