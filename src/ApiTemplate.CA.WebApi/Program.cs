using ApiTemplate.CA.Application;
using ApiTemplate.CA.Application.Interfaces;
using ApiTemplate.CA.Application.Services;
using ApiTemplate.CA.Infrastructure;
using ApiTemplate.CA.Infrastructure.Persistence;
using ApiTemplate.CA.WebApi.Exceptions;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("EmployeesDbConnection"),
        cfg => cfg.MigrationsHistoryTable("__EFMigrationsHistory")
    )
);

builder.Services.AddScoped<IAppDbContext>(sp => sp.GetRequiredService<AppDbContext>());

builder.Services.AddScoped<IAppService, AppService>();

builder.Services.AddApplication();

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference("/openapi");
}

app.UseHttpsRedirection();

app.UseInfrastructure();

app.UseAuthorization();
app.MapControllers();

app.Run();