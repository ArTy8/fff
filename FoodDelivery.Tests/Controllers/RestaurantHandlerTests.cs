using FoodDelivery.Clients;
using FoodDelivery.Controllers;
using FoodDelivery.Models.Restaurant;
using FoodDelivery.Shared.Exceptions;
using FoodDelivery.Tests.Fixtures;
using Moq;

namespace FoodDelivery.Tests.Controllers;

public class RestaurantHandlerTests
{
    private readonly Mock<IRestaurantClient> _clientMock;
    private readonly RestaurantHandler _handler;

    public RestaurantHandlerTests()
    {
        _clientMock = new Mock<IRestaurantClient>();
        _handler = new RestaurantHandler(_clientMock.Object);
    }

    [Fact]
    public async Task GetRestaurantAsync_WithValidId_ShouldReturnRestaurant()
    {
        // Arrange
        var restaurantId = "rest-1";
        var restaurant = TestData.CreateTestRestaurant(restaurantId);

        _clientMock
            .Setup(x => x.GetRestaurantByIdAsync(restaurantId))
            .ReturnsAsync(restaurant);

        // Act
        var result = await _handler.GetRestaurantAsync(restaurantId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(restaurantId, result.Id);
        Assert.Equal("Test Restaurant", result.Name);
    }

    [Fact]
    public async Task GetRestaurantAsync_WithEmptyId_ShouldThrowValidationException()
    {
        // Act & Assert
        await Assert.ThrowsAsync<ValidationException>(
            () => _handler.GetRestaurantAsync(string.Empty)
        );
    }

    [Fact]
    public async Task CreateRestaurantAsync_WithValidRequest_ShouldCreateRestaurant()
    {
        // Arrange
        var request = new CreateRestaurantRequest
        {
            Name = "New Restaurant",
            Address = "789 Main St"
        };
        var restaurant = new Restaurant
        {
            Id = "rest-new",
            Name = request.Name,
            Address = request.Address
        };

        _clientMock
            .Setup(x => x.CreateRestaurantAsync(request))
            .ReturnsAsync(restaurant);

        // Act
        var result = await _handler.CreateRestaurantAsync(request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("New Restaurant", result.Name);
    }

    [Fact]
    public async Task CreateRestaurantAsync_WithMissingName_ShouldThrowValidationException()
    {
        // Arrange
        var request = new CreateRestaurantRequest
        {
            Name = string.Empty,
            Address = "123 Test St"
        };

        // Act & Assert
        await Assert.ThrowsAsync<ValidationException>(
            () => _handler.CreateRestaurantAsync(request)
        );
    }

    [Fact]
    public async Task AddMenuItemAsync_WithValidItem_ShouldAddItem()
    {
        // Arrange
        var restaurantId = "rest-1";
        var item = new MenuItem
        {
            Id = "item-new",
            Name = "New Dish",
            Price = 15.99m,
            Description = "A new dish"
        };

        _clientMock
            .Setup(x => x.AddMenuItemAsync(restaurantId, item))
            .ReturnsAsync(item);

        // Act
        var result = await _handler.AddMenuItemAsync(restaurantId, item);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("New Dish", result.Name);
        Assert.Equal(15.99m, result.Price);
    }

    [Fact]
    public async Task AddMenuItemAsync_WithInvalidPrice_ShouldThrowValidationException()
    {
        // Arrange
        var restaurantId = "rest-1";
        var item = new MenuItem
        {
            Id = "item-new",
            Name = "New Dish",
            Price = -5m // Invalid price
        };

        // Act & Assert
        await Assert.ThrowsAsync<ValidationException>(
            () => _handler.AddMenuItemAsync(restaurantId, item)
        );
    }

    [Fact]
    public async Task GetRestaurantMenuAsync_WithValidRestaurant_ShouldReturnMenu()
    {
        // Arrange
        var restaurantId = "rest-1";
        var restaurant = TestData.CreateTestRestaurant(restaurantId);

        _clientMock
            .Setup(x => x.GetRestaurantByIdAsync(restaurantId))
            .ReturnsAsync(restaurant);

        // Act
        var result = await _handler.GetRestaurantMenuAsync(restaurantId);

        // Assert
        Assert.NotNull(result);
        Assert.NotEmpty(result);
        Assert.Equal(2, result.Count());
    }
}
