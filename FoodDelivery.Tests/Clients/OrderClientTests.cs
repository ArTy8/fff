using FoodDelivery.Clients;
using FoodDelivery.Models.Order;
using FoodDelivery.Shared.Exceptions;
using FoodDelivery.Tests.Fixtures;

namespace FoodDelivery.Tests.Clients;

public class OrderClientTests
{
    private readonly OrderClient _client;

    public OrderClientTests()
    {
        _client = new OrderClient();
    }

    [Fact]
    public async Task CreateOrderAsync_WithValidOrder_ShouldCreateOrder()
    {
        // Arrange
        var order = TestData.CreateTestOrder();

        // Act
        var result = await _client.CreateOrderAsync(order);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(order.Id, result.Id);
    }

    [Fact]
    public async Task CreateOrderAsync_WithMissingUserId_ShouldThrowValidationException()
    {
        // Arrange
        var order = TestData.CreateTestOrder();
        order.UserId = string.Empty;

        // Act & Assert
        await Assert.ThrowsAsync<ValidationException>(
            () => _client.CreateOrderAsync(order)
        );
    }

    [Fact]
    public async Task CreateOrderAsync_WithEmptyItems_ShouldThrowValidationException()
    {
        // Arrange
        var order = TestData.CreateTestOrder();
        order.Items.Clear();

        // Act & Assert
        await Assert.ThrowsAsync<ValidationException>(
            () => _client.CreateOrderAsync(order)
        );
    }

    [Fact]
    public async Task GetOrderByIdAsync_WithExistingOrder_ShouldReturnOrder()
    {
        // Arrange
        var order = TestData.CreateTestOrder();
        await _client.CreateOrderAsync(order);

        // Act
        var result = await _client.GetOrderByIdAsync(order.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(order.Id, result.Id);
    }

    [Fact]
    public async Task GetOrderByIdAsync_WithNonExistingOrder_ShouldThrowNotFoundException()
    {
        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(
            () => _client.GetOrderByIdAsync("nonexistent-id")
        );
    }

    [Fact]
    public async Task UpdateOrderStatusAsync_WithValidStatus_ShouldUpdateStatus()
    {
        // Arrange
        var order = TestData.CreateTestOrder();
        await _client.CreateOrderAsync(order);
        var newStatus = OrderStatus.Confirmed;

        // Act
        var result = await _client.UpdateOrderStatusAsync(order.Id, newStatus);

        // Assert
        Assert.Equal(newStatus, result.Status);
    }

    [Fact]
    public async Task UpdateOrderStatusAsync_WithDeliveredOrder_ShouldThrowConflictException()
    {
        // Arrange
        var order = TestData.CreateTestOrder();
        order.Status = OrderStatus.Delivered;
        await _client.CreateOrderAsync(order);

        // Act & Assert
        await Assert.ThrowsAsync<ConflictException>(
            () => _client.UpdateOrderStatusAsync(order.Id, OrderStatus.Preparing)
        );
    }

    [Fact]
    public async Task AssignCourierAsync_WithValidCourier_ShouldAssignCourier()
    {
        // Arrange
        var order = TestData.CreateTestOrder();
        await _client.CreateOrderAsync(order);
        var courierId = "courier-1";

        // Act
        var result = await _client.AssignCourierAsync(order.Id, courierId);

        // Assert
        Assert.Equal(courierId, result.CourierId);
        Assert.Equal(OrderStatus.InTransit, result.Status);
    }

    [Fact]
    public async Task GetOrdersByUserAsync_WithExistingUser_ShouldReturnOrders()
    {
        // Arrange
        var userId = "user-1";
        var order1 = TestData.CreateTestOrder("order-1", userId);
        var order2 = TestData.CreateTestOrder("order-2", userId);
        await _client.CreateOrderAsync(order1);
        await _client.CreateOrderAsync(order2);

        // Act
        var results = await _client.GetOrdersByUserAsync(userId);

        // Assert
        Assert.NotNull(results);
        Assert.Equal(2, results.Count());
    }
}
