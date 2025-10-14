using FluentValidation;
using JiraApi.Shared.Api;
using JiraApi.Shared.Api.Extensions;
using JiraApi.Shared.Api.Services;
using JiraApi.Shared.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace JiraApi.Features.Auth.Endpoints;

public class Login : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app
            .MapPost("/login", Handle)
            .WithRequestValidation<Request>();
    }

    private static async Task<Results<Ok<ApiResponse<Response>>, UnauthorizedHttpResult>> Handle(
        Request request,
        AppDBContext database,
        IOptions<Jwt.JwtSettings> jwtSettings,
        CancellationToken cancellationToken,
        HttpContext httpContext
    )
    {
        var user = await database.Users.FirstOrDefaultAsync(
            u => u.Email == request.Email,
            cancellationToken);

        if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            return TypedResults.Unauthorized();


        var settings = jwtSettings.Value;

        var token = Jwt.GenerateToken(user.Id,
            user.Email,
            $"{user.FirstName} {user.LastName}",
            jwtSettings.Value);

        var cookieOptions = new CookieOptions
        {
            HttpOnly = true,
            Secure = false,
            SameSite = SameSiteMode.Strict,
            Expires = DateTimeOffset.UtcNow.AddMinutes(jwtSettings.Value.ExpirationInMinutes),
            Path = "/"
        };

        httpContext.Response.Cookies.Append("jwt_token", $"Bearer {token}", cookieOptions);

        return TypedResults.Ok(ApiResponse<Response>.SuccessResponse(new Response(token), "Login successful"));
    }

    public record Request(string Email, string Password);

    public record Response(string Token);

    public class RequestValidator : AbstractValidator<Request>
    {
        public RequestValidator()
        {
            RuleFor(x => x.Email).NotEmpty().EmailAddress();
            RuleFor(x => x.Password).NotEmpty();
        }
    }
}