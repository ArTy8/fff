using FoodDelivery.Models.Restaurant;

namespace FoodDelivery.Clients;

public interface IRestaurantClient
{
    Task<Restaurant> GetRestaurantByIdAsync(string id);
    Task<IEnumerable<Restaurant>> GetAllRestaurantsAsync();
    Task<Restaurant> CreateRestaurantAsync(CreateRestaurantRequest request);
    Task<MenuItem> AddMenuItemAsync(string restaurantId, MenuItem item);
    Task<MenuItem> UpdateMenuItemAsync(string restaurantId, string itemId, MenuItem item);
    Task<MenuItem> GetMenuItemAsync(string restaurantId, string itemId);
}

public class RestaurantClient : IRestaurantClient
{
    // In-memory storage
    private readonly List<Restaurant> _restaurants = new();

    public RestaurantClient()
    {
        // Initialize with sample data
        InitializeSampleData();
    }

    public Task<Restaurant> GetRestaurantByIdAsync(string id)
    {
        var restaurant = _restaurants.FirstOrDefault(r => r.Id == id);
        if (restaurant is null)
            throw new KeyNotFoundException($"Restaurant with id {id} not found");
        return Task.FromResult(restaurant);
    }

    public Task<IEnumerable<Restaurant>> GetAllRestaurantsAsync()
    {
        return Task.FromResult(_restaurants.AsEnumerable());
    }

    public Task<Restaurant> CreateRestaurantAsync(CreateRestaurantRequest request)
    {
        var restaurant = new Restaurant
        {
            Name = request.Name,
            Address = request.Address
        };
        _restaurants.Add(restaurant);
        return Task.FromResult(restaurant);
    }

    public Task<MenuItem> AddMenuItemAsync(string restaurantId, MenuItem item)
    {
        var restaurant = _restaurants.FirstOrDefault(r => r.Id == restaurantId);
        if (restaurant is null)
            throw new KeyNotFoundException($"Restaurant with id {restaurantId} not found");

        restaurant.Menu.Add(item);
        return Task.FromResult(item);
    }

    public Task<MenuItem> UpdateMenuItemAsync(string restaurantId, string itemId, MenuItem item)
    {
        var restaurant = _restaurants.FirstOrDefault(r => r.Id == restaurantId);
        if (restaurant is null)
            throw new KeyNotFoundException($"Restaurant with id {restaurantId} not found");

        var existingItem = restaurant.Menu.FirstOrDefault(m => m.Id == itemId);
        if (existingItem is null)
            throw new KeyNotFoundException($"Menu item with id {itemId} not found");

        existingItem.Name = item.Name;
        existingItem.Description = item.Description;
        existingItem.Price = item.Price;
        existingItem.Available = item.Available;

        return Task.FromResult(existingItem);
    }

    public Task<MenuItem> GetMenuItemAsync(string restaurantId, string itemId)
    {
        var restaurant = _restaurants.FirstOrDefault(r => r.Id == restaurantId);
        if (restaurant is null)
            throw new KeyNotFoundException($"Restaurant with id {restaurantId} not found");

        var item = restaurant.Menu.FirstOrDefault(m => m.Id == itemId);
        if (item is null)
            throw new KeyNotFoundException($"Menu item with id {itemId} not found");

        return Task.FromResult(item);
    }

    private void InitializeSampleData()
    {
        var pizzeria = new Restaurant
        {
            Id = "rest-1",
            Name = "Pizza Palace",
            Address = "123 Main St",
            Menu = new List<MenuItem>
            {
                new MenuItem { Id = "item-1", Name = "Margherita", Price = 12.99m, Description = "Classic pizza" },
                new MenuItem { Id = "item-2", Name = "Pepperoni", Price = 14.99m, Description = "Pizza with pepperoni" }
            }
        };

        var burger = new Restaurant
        {
            Id = "rest-2",
            Name = "Burger Barn",
            Address = "456 Oak Ave",
            Menu = new List<MenuItem>
            {
                new MenuItem { Id = "item-3", Name = "Classic Burger", Price = 9.99m, Description = "Juicy beef burger" },
                new MenuItem { Id = "item-4", Name = "Deluxe Burger", Price = 12.99m, Description = "Premium burger" }
            }
        };

        _restaurants.Add(pizzeria);
        _restaurants.Add(burger);
    }
}
