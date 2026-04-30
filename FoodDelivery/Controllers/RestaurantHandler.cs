using FoodDelivery.Models.Restaurant;
using FoodDelivery.Shared.Exceptions;

namespace FoodDelivery.Controllers;

public class RestaurantHandler
{
    private readonly IRestaurantClient _client;

    public RestaurantHandler(IRestaurantClient client)
    {
        _client = client;
    }

    public async Task<Restaurant> GetRestaurantAsync(string restaurantId)
    {
        if (string.IsNullOrEmpty(restaurantId))
            throw new ValidationException("Restaurant ID cannot be empty");

        return await _client.GetRestaurantByIdAsync(restaurantId);
    }

    public async Task<IEnumerable<Restaurant>> GetAllRestaurantsAsync()
    {
        return await _client.GetAllRestaurantsAsync();
    }

    public async Task<Restaurant> CreateRestaurantAsync(CreateRestaurantRequest request)
    {
        if (string.IsNullOrEmpty(request.Name))
            throw new ValidationException("Restaurant name is required");
        if (string.IsNullOrEmpty(request.Address))
            throw new ValidationException("Restaurant address is required");

        return await _client.CreateRestaurantAsync(request);
    }

    public async Task<IEnumerable<MenuItem>> GetRestaurantMenuAsync(string restaurantId)
    {
        if (string.IsNullOrEmpty(restaurantId))
            throw new ValidationException("Restaurant ID cannot be empty");

        var restaurant = await _client.GetRestaurantByIdAsync(restaurantId);
        return restaurant.Menu;
    }

    public async Task<MenuItem> AddMenuItemAsync(string restaurantId, MenuItem item)
    {
        if (string.IsNullOrEmpty(restaurantId))
            throw new ValidationException("Restaurant ID cannot be empty");
        if (string.IsNullOrEmpty(item.Name))
            throw new ValidationException("Menu item name is required");
        if (item.Price <= 0)
            throw new ValidationException("Menu item price must be greater than 0");

        return await _client.AddMenuItemAsync(restaurantId, item);
    }

    public async Task<MenuItem> UpdateMenuItemAsync(string restaurantId, string itemId, MenuItem item)
    {
        if (string.IsNullOrEmpty(restaurantId))
            throw new ValidationException("Restaurant ID cannot be empty");
        if (string.IsNullOrEmpty(itemId))
            throw new ValidationException("Menu item ID cannot be empty");
        if (string.IsNullOrEmpty(item.Name))
            throw new ValidationException("Menu item name is required");
        if (item.Price <= 0)
            throw new ValidationException("Menu item price must be greater than 0");

        return await _client.UpdateMenuItemAsync(restaurantId, itemId, item);
    }
}
