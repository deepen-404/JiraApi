using System.Diagnostics;
using FluentValidation;
using JiraApi.shared.config;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services.AddAutoMapper(
    cfg => { },
    typeof(MappingConfig)
);

builder.Services.AddValidatorsFromAssemblyContaining<Program>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(options => { options.Theme = ScalarTheme.DeepSpace; });

    Process.Start(new ProcessStartInfo
    {
        FileName = "http://localhost:5069/scalar/v1",
        UseShellExecute = true
    });
}

app.MapGet("/api/health-check", () => Results.Ok());


app.Run();