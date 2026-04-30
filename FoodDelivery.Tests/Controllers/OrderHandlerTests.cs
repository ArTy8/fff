using FoodDelivery.Clients;
using FoodDelivery.Controllers;
using FoodDelivery.Models.Order;
using FoodDelivery.Shared.Exceptions;
using FoodDelivery.Tests.Fixtures;
using Moq;

namespace FoodDelivery.Tests.Controllers;

public class OrderHandlerTests
{
    private readonly Mock<IOrderClient> _orderClientMock;
    private readonly Mock<IRestaurantClient> _restaurantClientMock;
    private readonly Mock<ICourierClient> _courierClientMock;
    private readonly OrderHandler _handler;

    public OrderHandlerTests()
    {
        _orderClientMock = new Mock<IOrderClient>();
        _restaurantClientMock = new Mock<IRestaurantClient>();
        _courierClientMock = new Mock<ICourierClient>();
        _handler = new OrderHandler(_orderClientMock.Object, _restaurantClientMock.Object, _courierClientMock.Object);
    }

    [Fact]
    public async Task CreateOrderAsync_WithValidRequest_ShouldCreateOrder()
    {
        // Arrange
        var userId = "user-1";
        var restaurantId = "rest-1";
        var restaurant = TestData.CreateTestRestaurant(restaurantId);
        var request = TestData.CreateTestOrderRequest(restaurantId);
        var expectedOrder = TestData.CreateTestOrder("order-1", userId, restaurantId);

        _restaurantClientMock
            .Setup(x => x.GetRestaurantByIdAsync(restaurantId))
            .ReturnsAsync(restaurant);

        _restaurantClientMock
            .Setup(x => x.GetMenuItemAsync(restaurantId, "item-1"))
            .ReturnsAsync(restaurant.Menu[0]);

        _orderClientMock
            .Setup(x => x.CreateOrderAsync(It.IsAny<Order>()))
            .ReturnsAsync(expectedOrder);

        // Act
        var result = await _handler.CreateOrderAsync(userId, request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(userId, result.UserId);
        Assert.Equal(restaurantId, result.RestaurantId);
        Assert.Single(result.Items);
    }

    [Fact]
    public async Task CreateOrderAsync_WithMissingUserId_ShouldThrowValidationException()
    {
        // Arrange
        var request = TestData.CreateTestOrderRequest();

        // Act & Assert
        await Assert.ThrowsAsync<ValidationException>(
            () => _handler.CreateOrderAsync(string.Empty, request)
        );
    }

    [Fact]
    public async Task CreateOrderAsync_WithEmptyItems_ShouldThrowValidationException()
    {
        // Arrange
        var userId = "user-1";
        var request = new CreateOrderRequest
        {
            RestaurantId = "rest-1",
            Items = new List<OrderItemRequest>(),
            DeliveryAddress = "123 Test St"
        };

        // Act & Assert
        await Assert.ThrowsAsync<ValidationException>(
            () => _handler.CreateOrderAsync(userId, request)
        );
    }

    [Fact]
    public async Task UpdateOrderStatusAsync_WithValidTransition_ShouldUpdateStatus()
    {
        // Arrange
        var orderId = "order-1";
        var order = TestData.CreateTestOrder(orderId);
        var newStatus = OrderStatus.Confirmed;
        var updatedOrder = TestData.CreateTestOrder(orderId);
        updatedOrder.Status = newStatus;

        _orderClientMock
            .Setup(x => x.GetOrderByIdAsync(orderId))
            .ReturnsAsync(order);

        _orderClientMock
            .Setup(x => x.UpdateOrderStatusAsync(orderId, newStatus))
            .ReturnsAsync(updatedOrder);

        // Act
        var result = await _handler.UpdateOrderStatusAsync(orderId, newStatus);

        // Assert
        Assert.Equal(newStatus, result.Status);
    }

    [Fact]
    public async Task UpdateOrderStatusAsync_WithInvalidTransition_ShouldThrowConflictException()
    {
        // Arrange
        var orderId = "order-1";
        var order = TestData.CreateTestOrder(orderId);
        order.Status = OrderStatus.Delivered; // Final status
        var newStatus = OrderStatus.Pending; // Invalid transition

        _orderClientMock
            .Setup(x => x.GetOrderByIdAsync(orderId))
            .ReturnsAsync(order);

        // Act & Assert
        await Assert.ThrowsAsync<ConflictException>(
            () => _handler.UpdateOrderStatusAsync(orderId, newStatus)
        );
    }

    [Fact]
    public async Task AutoAssignCourierAsync_WithAvailableCourier_ShouldAssignCourier()
    {
        // Arrange
        var orderId = "order-1";
        var courierId = "courier-1";
        var order = TestData.CreateTestOrder(orderId);
        var courier = new FoodDelivery.Models.Courier.Courier
        {
            Id = courierId,
            Name = "Test Courier",
            Phone = "+1234567890",
            Status = FoodDelivery.Models.Courier.CourierStatus.Available
        };

        var updatedOrder = TestData.CreateTestOrder(orderId);
        updatedOrder.CourierId = courierId;

        _orderClientMock
            .Setup(x => x.GetOrderByIdAsync(orderId))
            .ReturnsAsync(order);

        _courierClientMock
            .Setup(x => x.GetAvailableCouriersAsync())
            .ReturnsAsync(new List<FoodDelivery.Models.Courier.Courier> { courier });

        _courierClientMock
            .Setup(x => x.GetCourierByIdAsync(courierId))
            .ReturnsAsync(courier);

        _orderClientMock
            .Setup(x => x.AssignCourierAsync(orderId, courierId))
            .ReturnsAsync(updatedOrder);

        _courierClientMock
            .Setup(x => x.AssignOrderToCourierAsync(courierId, orderId))
            .ReturnsAsync(courier);

        // Act
        var result = await _handler.AutoAssignCourierAsync(orderId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(courierId, result.CourierId);
    }

    [Fact]
    public async Task AutoAssignCourierAsync_WithNoCourierAvailable_ShouldThrowConflictException()
    {
        // Arrange
        var orderId = "order-1";
        var order = TestData.CreateTestOrder(orderId);

        _orderClientMock
            .Setup(x => x.GetOrderByIdAsync(orderId))
            .ReturnsAsync(order);

        _courierClientMock
            .Setup(x => x.GetAvailableCouriersAsync())
            .ReturnsAsync(new List<FoodDelivery.Models.Courier.Courier>());

        // Act & Assert
        await Assert.ThrowsAsync<ConflictException>(
            () => _handler.AutoAssignCourierAsync(orderId)
        );
    }
}
