using JiraApi.Features.Auth;
using JiraApi.Features.Auth.Endpoints;
using JiraApi.Shared.Api;
using JiraApi.Shared.Api.Filters;

namespace JiraApi.Shared;

public static class Endpoint

{
    public static void MapEndpoints(this IEndpointRouteBuilder app)
    {
        var endpoints = app.MapGroup("").AddEndpointFilter<RequestLoggingFilter>().WithOpenApi();
        endpoints.MapAuthenticationEndpoints();
    }

    private static void MapAuthenticationEndpoints(this IEndpointRouteBuilder app)
    {
        var endpoints = app.MapGroup("/auth").WithTags("Authentication");

        endpoints.MapPublicGroup()
            .MapEndpoint<Register>()
            .MapEndpoint<Login>();
    }

    private static RouteGroupBuilder MapPublicGroup(this IEndpointRouteBuilder app, string? prefix = null)
    {
        return app.MapGroup(prefix ?? string.Empty)
            .AllowAnonymous();
    }

    private static IEndpointRouteBuilder MapEndpoint<TEndpoint>(this IEndpointRouteBuilder app)
        where TEndpoint : IEndpoint
    {
        TEndpoint.Map(app);
        return app;
    }
}