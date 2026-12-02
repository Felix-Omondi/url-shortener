using Microsoft.EntityFrameworkCore;
using RedisCachingLibrary;
using Scalar.AspNetCore;
using url_shortener.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

string connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? "";
System.Console.WriteLine($"CONNECTION STRING: {connectionString}");
builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString: connectionString).UseSnakeCaseNamingConvention());

builder.Services.AddControllers();

builder.Services.AddStackExchangeRedisCache(options =>
{
    // options.Configuration = "localhost:6379";
    options.Configuration = builder.Configuration.GetConnectionString("Redis");
    options.InstanceName = "MyApp_";
});

builder.Services.AddScoped<IRedisCacheService, RedisCacheService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseRouting();

app.MapControllers();

app.Run();
