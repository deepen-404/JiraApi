using System.Diagnostics;
using FluentValidation;
using JiraApi.Shared;
using JiraApi.Shared.Api.Services;
using JiraApi.shared.config;
using JiraApi.Shared.Models;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDBContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.Configure<Jwt.JwtSettings>(builder.Configuration.GetSection("JwtSettings"));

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


app.MapEndpoints();

app.MapGet("/api/health-check", () => Results.Ok());


app.Run();