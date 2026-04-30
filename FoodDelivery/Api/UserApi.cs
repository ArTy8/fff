using FoodDelivery.Controllers;
using FoodDelivery.Models.User;
using FoodDelivery.Shared.Responses;

namespace FoodDelivery.Api;

public static class UserApi
{
    public static RouteGroupBuilder MapUserApi(this RouteGroupBuilder group)
    {
        group.MapPost("/auth/register", RegisterAsync)
            .WithName("Register")
            .WithOpenApi();

        group.MapPost("/auth/login", LoginAsync)
            .WithName("Login")
            .WithOpenApi();

        group.MapGet("/users/{userId}", GetUserAsync)
            .WithName("GetUser")
            .WithOpenApi();

        return group;
    }

    private static async Task<ApiResponse<LoginResponse>> RegisterAsync(
        UserHandler handler,
        RegisterRequest request)
    {
        try
        {
            var result = await handler.RegisterAsync(request);
            return ApiResponse<LoginResponse>.SuccessResponse(result, "User registered successfully");
        }
        catch (Exception ex)
        {
            return ApiResponse<LoginResponse>.ErrorResponse(ex.Message);
        }
    }

    private static async Task<ApiResponse<LoginResponse>> LoginAsync(
        UserHandler handler,
        LoginRequest request)
    {
        try
        {
            var result = await handler.LoginAsync(request);
            return ApiResponse<LoginResponse>.SuccessResponse(result, "Login successful");
        }
        catch (Exception ex)
        {
            return ApiResponse<LoginResponse>.ErrorResponse(ex.Message);
        }
    }

    private static async Task<ApiResponse<UserDto>> GetUserAsync(
        UserHandler handler,
        string userId)
    {
        try
        {
            var result = await handler.GetUserAsync(userId);
            return ApiResponse<UserDto>.SuccessResponse(result);
        }
        catch (Exception ex)
        {
            return ApiResponse<UserDto>.ErrorResponse(ex.Message);
        }
    }
}
