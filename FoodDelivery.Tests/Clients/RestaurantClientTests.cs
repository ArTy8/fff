using FoodDelivery.Clients;
using FoodDelivery.Models.Restaurant;
using FoodDelivery.Tests.Fixtures;

namespace FoodDelivery.Tests.Clients;

public class RestaurantClientTests
{
    private readonly RestaurantClient _client;

    public RestaurantClientTests()
    {
        _client = new RestaurantClient();
    }

    [Fact]
    public async Task GetAllRestaurantsAsync_ShouldReturnRestaurants()
    {
        // Act
        var results = await _client.GetAllRestaurantsAsync();

        // Assert
        Assert.NotNull(results);
        Assert.NotEmpty(results);
    }

    [Fact]
    public async Task GetRestaurantByIdAsync_WithExistingId_ShouldReturnRestaurant()
    {
        // Act
        var result = await _client.GetRestaurantByIdAsync("rest-1");

        // Assert
        Assert.NotNull(result);
        Assert.Equal("rest-1", result.Id);
        Assert.Equal("Pizza Palace", result.Name);
    }

    [Fact]
    public async Task GetRestaurantByIdAsync_WithNonExistingId_ShouldThrowKeyNotFoundException()
    {
        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => _client.GetRestaurantByIdAsync("nonexistent-id")
        );
    }

    [Fact]
    public async Task CreateRestaurantAsync_WithValidRequest_ShouldCreateRestaurant()
    {
        // Arrange
        var request = new CreateRestaurantRequest
        {
            Name = "New Place",
            Address = "999 New St"
        };

        // Act
        var result = await _client.CreateRestaurantAsync(request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("New Place", result.Name);
    }

    [Fact]
    public async Task AddMenuItemAsync_WithValidItem_ShouldAddItem()
    {
        // Arrange
        var restaurantId = "rest-1";
        var item = new MenuItem
        {
            Name = "New Item",
            Price = 20.00m,
            Description = "New menu item"
        };

        // Act
        var result = await _client.AddMenuItemAsync(restaurantId, item);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("New Item", result.Name);
        Assert.Equal(20.00m, result.Price);
    }

    [Fact]
    public async Task GetMenuItemAsync_WithExistingItem_ShouldReturnItem()
    {
        // Act
        var result = await _client.GetMenuItemAsync("rest-1", "item-1");

        // Assert
        Assert.NotNull(result);
        Assert.Equal("item-1", result.Id);
        Assert.Equal("Margherita", result.Name);
    }

    [Fact]
    public async Task UpdateMenuItemAsync_WithValidData_ShouldUpdateItem()
    {
        // Arrange
        var restaurantId = "rest-1";
        var itemId = "item-1";
        var updatedItem = new MenuItem
        {
            Name = "Updated Margherita",
            Price = 14.99m,
            Description = "Updated description",
            Available = true
        };

        // Act
        var result = await _client.UpdateMenuItemAsync(restaurantId, itemId, updatedItem);

        // Assert
        Assert.Equal("Updated Margherita", result.Name);
        Assert.Equal(14.99m, result.Price);
    }
}
