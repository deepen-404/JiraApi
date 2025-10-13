using FluentValidation;
using JiraApi.Shared.Api;
using JiraApi.Shared.Api.Extensions;
using JiraApi.Shared.Api.Services;
using JiraApi.Shared.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace JiraApi.Features.Auth.Endpoints;

public class Register : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app
            .MapPost("/register", Handle)
            .WithRequestValidation<Request>();
    }

    private static async Task<Results<Ok<Response>, BadRequest<object>>> Handle(
        Request request,
        AppDBContext database,
        IOptions<Jwt.JwtSettings> jwtSettings,
        CancellationToken cancellationToken)
    {
        if (await database.Users.AnyAsync(u => u.Email == request.Email, cancellationToken))
            return TypedResults.BadRequest<object>(new { message = "User with this email already exists" });

        var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = request.Email,
            PasswordHash = passwordHash,
            FirstName = request.FirstName,
            LastName = request.LastName,
            CreatedAt = DateTime.UtcNow
        };

        await database.Users.AddAsync(user, cancellationToken);
        await database.SaveChangesAsync(cancellationToken);

        var token = Jwt.GenerateToken(user.Id,
            user.Email,
            $"{user.FirstName} {user.LastName}",
            jwtSettings.Value);

        var response = new Response(token, "User registered successfully");
        return TypedResults.Ok(response);
    }

    public record Request(string Email, string Password, string FirstName, string LastName);

    public record Response(string Token, string Message);

    public class RequestValidator : AbstractValidator<Request>
    {
        public RequestValidator()
        {
            RuleFor(x => x.Email).NotEmpty().EmailAddress();
            RuleFor(x => x.Password).NotEmpty().MinimumLength(6);
            RuleFor(x => x.FirstName).NotEmpty().MaximumLength(50);
            RuleFor(x => x.LastName).NotEmpty().MaximumLength(50);
        }
    }
}