using FoodDelivery.Models.Order;
using FoodDelivery.Shared.Exceptions;

namespace FoodDelivery.Controllers;

public class OrderHandler
{
    private readonly IOrderClient _orderClient;
    private readonly IRestaurantClient _restaurantClient;
    private readonly ICourierClient _courierClient;

    public OrderHandler(IOrderClient orderClient, IRestaurantClient restaurantClient, ICourierClient courierClient)
    {
        _orderClient = orderClient;
        _restaurantClient = restaurantClient;
        _courierClient = courierClient;
    }

    public async Task<Order> GetOrderAsync(string orderId)
    {
        if (string.IsNullOrEmpty(orderId))
            throw new ValidationException("Order ID cannot be empty");

        return await _orderClient.GetOrderByIdAsync(orderId);
    }

    public async Task<IEnumerable<Order>> GetUserOrdersAsync(string userId)
    {
        if (string.IsNullOrEmpty(userId))
            throw new ValidationException("User ID cannot be empty");

        return await _orderClient.GetOrdersByUserAsync(userId);
    }

    public async Task<Order> CreateOrderAsync(string userId, CreateOrderRequest request)
    {
        if (string.IsNullOrEmpty(userId))
            throw new ValidationException("User ID cannot be empty");
        if (string.IsNullOrEmpty(request.RestaurantId))
            throw new ValidationException("Restaurant ID is required");
        if (!request.Items.Any())
            throw new ValidationException("Order must contain at least one item");
        if (string.IsNullOrEmpty(request.DeliveryAddress))
            throw new ValidationException("Delivery address is required");

        // Validate restaurant exists
        var restaurant = await _restaurantClient.GetRestaurantByIdAsync(request.RestaurantId);

        // Build order
        var order = new Order
        {
            UserId = userId,
            RestaurantId = request.RestaurantId,
            DeliveryAddress = request.DeliveryAddress
        };

        decimal totalPrice = 0;

        // Add items and validate they exist
        foreach (var itemRequest in request.Items)
        {
            var menuItem = await _restaurantClient.GetMenuItemAsync(request.RestaurantId, itemRequest.MenuItemId);

            if (!menuItem.Available)
                throw new ConflictException($"Menu item '{menuItem.Name}' is not available");

            if (itemRequest.Quantity <= 0)
                throw new ValidationException("Item quantity must be greater than 0");

            var itemPrice = menuItem.Price * itemRequest.Quantity;
            totalPrice += itemPrice;

            order.Items.Add(new OrderItem
            {
                MenuItemId = itemRequest.MenuItemId,
                MenuItemName = menuItem.Name,
                Quantity = itemRequest.Quantity,
                Price = menuItem.Price
            });
        }

        order.TotalPrice = totalPrice;

        return await _orderClient.CreateOrderAsync(order);
    }

    public async Task<Order> UpdateOrderStatusAsync(string orderId, OrderStatus newStatus)
    {
        if (string.IsNullOrEmpty(orderId))
            throw new ValidationException("Order ID cannot be empty");

        var order = await _orderClient.GetOrderByIdAsync(orderId);

        // Validate status transitions
        if (!IsValidStatusTransition(order.Status, newStatus))
            throw new ConflictException($"Cannot transition from {order.Status} to {newStatus}");

        return await _orderClient.UpdateOrderStatusAsync(orderId, newStatus);
    }

    public async Task<Order> AssignCourierAsync(string orderId, string courierId)
    {
        if (string.IsNullOrEmpty(orderId))
            throw new ValidationException("Order ID cannot be empty");
        if (string.IsNullOrEmpty(courierId))
            throw new ValidationException("Courier ID cannot be empty");

        // Validate courier exists and is available
        var courier = await _courierClient.GetCourierByIdAsync(courierId);
        if (courier.Status != Models.Courier.CourierStatus.Available)
            throw new ConflictException($"Courier is not available (current status: {courier.Status})");

        // Assign courier to order
        var order = await _orderClient.AssignCourierAsync(orderId, courierId);

        // Update courier status
        await _courierClient.AssignOrderToCourierAsync(courierId, orderId);

        return order;
    }

    public async Task<Order> AutoAssignCourierAsync(string orderId)
    {
        if (string.IsNullOrEmpty(orderId))
            throw new ValidationException("Order ID cannot be empty");

        var order = await _orderClient.GetOrderByIdAsync(orderId);

        // Find available courier
        var availableCouriers = await _courierClient.GetAvailableCouriersAsync();
        var courier = availableCouriers.FirstOrDefault();

        if (courier is null)
            throw new ConflictException("No available couriers at the moment");

        return await AssignCourierAsync(orderId, courier.Id);
    }

    public async Task<Order> CompleteDeliveryAsync(string orderId)
    {
        if (string.IsNullOrEmpty(orderId))
            throw new ValidationException("Order ID cannot be empty");

        var order = await _orderClient.UpdateOrderStatusAsync(orderId, OrderStatus.Delivered);

        if (!string.IsNullOrEmpty(order.CourierId))
        {
            await _courierClient.CompleteDeliveryAsync(order.CourierId);
        }

        return order;
    }

    private bool IsValidStatusTransition(OrderStatus from, OrderStatus to)
    {
        // Define valid transitions
        var validTransitions = new Dictionary<OrderStatus, List<OrderStatus>>
        {
            { OrderStatus.Pending, new List<OrderStatus> { OrderStatus.Confirmed, OrderStatus.Cancelled } },
            { OrderStatus.Confirmed, new List<OrderStatus> { OrderStatus.Preparing, OrderStatus.Cancelled } },
            { OrderStatus.Preparing, new List<OrderStatus> { OrderStatus.ReadyForPickup, OrderStatus.Cancelled } },
            { OrderStatus.ReadyForPickup, new List<OrderStatus> { OrderStatus.InTransit } },
            { OrderStatus.InTransit, new List<OrderStatus> { OrderStatus.Delivered } },
            { OrderStatus.Delivered, new List<OrderStatus>() },
            { OrderStatus.Cancelled, new List<OrderStatus>() }
        };

        if (validTransitions.TryGetValue(from, out var transitions))
        {
            return transitions.Contains(to);
        }

        return false;
    }
}
