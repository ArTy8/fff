using System.Text.Json.Serialization;
using DotEnv.Core;
using FoodDelivery.Api;
using FoodDelivery.Clients;
using FoodDelivery.Controllers;
using FoodDelivery.Shared.Auth;

var builder = WebApplication.CreateBuilder(args);

// Loading configuration as environment variables from the .env file.
new EnvLoader().Load();
builder.Configuration.AddEnvironmentVariables();

// Add services to the container.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApiDocument(config =>
{
    config.DocumentName = "FoodDeliveryAPI";
    config.Title = "Food Delivery System API";
    config.Version = "v1";
});

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(
        new JsonStringEnumConverter()
    );
});

// Register Clients (Data Access Layer)
builder.Services.AddSingleton<IRestaurantClient, RestaurantClient>();
builder.Services.AddSingleton<IOrderClient, OrderClient>();
builder.Services.AddSingleton<ICourierClient, CourierClient>();
builder.Services.AddSingleton<IUserClient, UserClient>();

// Register Controllers (Use Cases / Business Logic)
builder.Services.AddSingleton<RestaurantHandler>();
builder.Services.AddSingleton<OrderHandler>();
builder.Services.AddSingleton<CourierHandler>();
builder.Services.AddSingleton<UserHandler>();

// Register Auth services
builder.Services.AddSingleton<PasswordHasher>();
builder.Services.AddSingleton<JwtTokenProvider>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseOpenApi();
    app.UseSwaggerUi();
    app.UseDeveloperExceptionPage();
}

app.MapGroup("/api/v1")
    .MapRestaurantApi()
    .MapOrderApi()
    .MapCourierApi()
    .MapUserApi();

app.Run();
