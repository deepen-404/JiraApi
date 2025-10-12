namespace JiraApi.Features.Auth;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/auth")
            .WithTags("Authentication");

        group.MapPost("/register", Register.HandleAsync)
            .WithName("Register")
            .WithOpenApi();

        group.MapPost("/login", Login.HandleAsync)
            .WithName("Login")
            .WithOpenApi();
    }
}