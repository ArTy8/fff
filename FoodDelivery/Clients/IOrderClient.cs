using FoodDelivery.Models.Order;
using FoodDelivery.Shared.Exceptions;

namespace FoodDelivery.Clients;

public interface IOrderClient
{
    Task<Order> GetOrderByIdAsync(string id);
    Task<IEnumerable<Order>> GetOrdersByUserAsync(string userId);
    Task<IEnumerable<Order>> GetOrdersByRestaurantAsync(string restaurantId);
    Task<Order> CreateOrderAsync(Order order);
    Task<Order> UpdateOrderStatusAsync(string orderId, OrderStatus status);
    Task<Order> AssignCourierAsync(string orderId, string courierId);
}

public class OrderClient : IOrderClient
{
    private readonly List<Order> _orders = new();

    public Task<Order> GetOrderByIdAsync(string id)
    {
        var order = _orders.FirstOrDefault(o => o.Id == id);
        if (order is null)
            throw new NotFoundException($"Order with id {id} not found");
        return Task.FromResult(order);
    }

    public Task<IEnumerable<Order>> GetOrdersByUserAsync(string userId)
    {
        return Task.FromResult(_orders.Where(o => o.UserId == userId).AsEnumerable());
    }

    public Task<IEnumerable<Order>> GetOrdersByRestaurantAsync(string restaurantId)
    {
        return Task.FromResult(_orders.Where(o => o.RestaurantId == restaurantId).AsEnumerable());
    }

    public Task<Order> CreateOrderAsync(Order order)
    {
        if (string.IsNullOrEmpty(order.UserId))
            throw new ValidationException("UserId is required");
        if (string.IsNullOrEmpty(order.RestaurantId))
            throw new ValidationException("RestaurantId is required");
        if (!order.Items.Any())
            throw new ValidationException("Order must contain at least one item");

        _orders.Add(order);
        return Task.FromResult(order);
    }

    public Task<Order> UpdateOrderStatusAsync(string orderId, OrderStatus status)
    {
        var order = _orders.FirstOrDefault(o => o.Id == orderId);
        if (order is null)
            throw new NotFoundException($"Order with id {orderId} not found");

        // Validate status transitions
        if (order.Status == OrderStatus.Delivered || order.Status == OrderStatus.Cancelled)
            throw new ConflictException($"Cannot update status of {order.Status} order");

        order.Status = status;

        if (status == OrderStatus.Delivered)
            order.DeliveredAt = DateTime.UtcNow;

        return Task.FromResult(order);
    }

    public Task<Order> AssignCourierAsync(string orderId, string courierId)
    {
        var order = _orders.FirstOrDefault(o => o.Id == orderId);
        if (order is null)
            throw new NotFoundException($"Order with id {orderId} not found");

        if (order.Status != OrderStatus.ReadyForPickup && order.Status != OrderStatus.Pending)
            throw new ConflictException($"Cannot assign courier to order in {order.Status} status");

        order.CourierId = courierId;
        order.Status = OrderStatus.InTransit;
        return Task.FromResult(order);
    }
}
