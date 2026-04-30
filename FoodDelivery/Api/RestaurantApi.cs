using FoodDelivery.Controllers;
using FoodDelivery.Models.Restaurant;
using FoodDelivery.Shared.Responses;

namespace FoodDelivery.Api;

public static class RestaurantApi
{
    public static RouteGroupBuilder MapRestaurantApi(this RouteGroupBuilder group)
    {
        group.MapGet("/restaurants", GetAllRestaurantsAsync)
            .WithName("GetAllRestaurants")
            .WithOpenApi();

        group.MapGet("/restaurants/{restaurantId}", GetRestaurantAsync)
            .WithName("GetRestaurant")
            .WithOpenApi();

        group.MapPost("/restaurants", CreateRestaurantAsync)
            .WithName("CreateRestaurant")
            .WithOpenApi();

        group.MapGet("/restaurants/{restaurantId}/menu", GetRestaurantMenuAsync)
            .WithName("GetRestaurantMenu")
            .WithOpenApi();

        group.MapPost("/restaurants/{restaurantId}/menu", AddMenuItemAsync)
            .WithName("AddMenuItem")
            .WithOpenApi();

        group.MapPut("/restaurants/{restaurantId}/menu/{itemId}", UpdateMenuItemAsync)
            .WithName("UpdateMenuItem")
            .WithOpenApi();

        return group;
    }

    private static async Task<ApiResponse<IEnumerable<RestaurantDto>>> GetAllRestaurantsAsync(
        RestaurantHandler handler)
    {
        try
        {
            var restaurants = await handler.GetAllRestaurantsAsync();
            var dtos = restaurants.Select(r => MapToDto(r));
            return ApiResponse<IEnumerable<RestaurantDto>>.SuccessResponse(dtos);
        }
        catch (Exception ex)
        {
            return ApiResponse<IEnumerable<RestaurantDto>>.ErrorResponse(ex.Message);
        }
    }

    private static async Task<ApiResponse<RestaurantDto>> GetRestaurantAsync(
        RestaurantHandler handler,
        string restaurantId)
    {
        try
        {
            var restaurant = await handler.GetRestaurantAsync(restaurantId);
            var dto = MapToDto(restaurant);
            return ApiResponse<RestaurantDto>.SuccessResponse(dto);
        }
        catch (Exception ex)
        {
            return ApiResponse<RestaurantDto>.ErrorResponse(ex.Message);
        }
    }

    private static async Task<ApiResponse<RestaurantDto>> CreateRestaurantAsync(
        RestaurantHandler handler,
        CreateRestaurantRequest request)
    {
        try
        {
            var restaurant = await handler.CreateRestaurantAsync(request);
            var dto = MapToDto(restaurant);
            return ApiResponse<RestaurantDto>.SuccessResponse(dto, "Restaurant created successfully");
        }
        catch (Exception ex)
        {
            return ApiResponse<RestaurantDto>.ErrorResponse(ex.Message);
        }
    }

    private static async Task<ApiResponse<IEnumerable<MenuItemDto>>> GetRestaurantMenuAsync(
        RestaurantHandler handler,
        string restaurantId)
    {
        try
        {
            var items = await handler.GetRestaurantMenuAsync(restaurantId);
            var dtos = items.Select(i => MapToDto(i));
            return ApiResponse<IEnumerable<MenuItemDto>>.SuccessResponse(dtos);
        }
        catch (Exception ex)
        {
            return ApiResponse<IEnumerable<MenuItemDto>>.ErrorResponse(ex.Message);
        }
    }

    private static async Task<ApiResponse<MenuItemDto>> AddMenuItemAsync(
        RestaurantHandler handler,
        string restaurantId,
        MenuItem item)
    {
        try
        {
            var result = await handler.AddMenuItemAsync(restaurantId, item);
            var dto = MapToDto(result);
            return ApiResponse<MenuItemDto>.SuccessResponse(dto, "Menu item added successfully");
        }
        catch (Exception ex)
        {
            return ApiResponse<MenuItemDto>.ErrorResponse(ex.Message);
        }
    }

    private static async Task<ApiResponse<MenuItemDto>> UpdateMenuItemAsync(
        RestaurantHandler handler,
        string restaurantId,
        string itemId,
        MenuItem item)
    {
        try
        {
            var result = await handler.UpdateMenuItemAsync(restaurantId, itemId, item);
            var dto = MapToDto(result);
            return ApiResponse<MenuItemDto>.SuccessResponse(dto, "Menu item updated successfully");
        }
        catch (Exception ex)
        {
            return ApiResponse<MenuItemDto>.ErrorResponse(ex.Message);
        }
    }

    private static RestaurantDto MapToDto(Restaurant restaurant)
    {
        return new RestaurantDto
        {
            Id = restaurant.Id,
            Name = restaurant.Name,
            Address = restaurant.Address,
            Rating = restaurant.Rating,
            Menu = restaurant.Menu.Select(MapToDto).ToList()
        };
    }

    private static MenuItemDto MapToDto(MenuItem item)
    {
        return new MenuItemDto
        {
            Id = item.Id,
            Name = item.Name,
            Description = item.Description,
            Price = item.Price,
            Available = item.Available
        };
    }
}
