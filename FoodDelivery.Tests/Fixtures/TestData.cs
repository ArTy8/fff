using FoodDelivery.Models.Order;
using FoodDelivery.Models.Restaurant;
using FoodDelivery.Models.User;

namespace FoodDelivery.Tests.Fixtures;

public static class TestData
{
    public static User CreateTestUser(string id = "user-1", string email = "test@example.com")
    {
        return new User
        {
            Id = id,
            Email = email,
            PasswordHash = "hashedPassword",
            Name = "Test User",
            Phone = "+1234567890",
            CreatedAt = DateTime.UtcNow
        };
    }

    public static Restaurant CreateTestRestaurant(string id = "rest-1", string name = "Test Restaurant")
    {
        return new Restaurant
        {
            Id = id,
            Name = name,
            Address = "123 Test St",
            Rating = 4.5m,
            Menu = new List<MenuItem>
            {
                new MenuItem
                {
                    Id = "item-1",
                    Name = "Burger",
                    Description = "Delicious burger",
                    Price = 9.99m,
                    Available = true
                },
                new MenuItem
                {
                    Id = "item-2",
                    Name = "Pizza",
                    Description = "Cheesy pizza",
                    Price = 12.99m,
                    Available = true
                }
            }
        };
    }

    public static Order CreateTestOrder(string orderId = "order-1", string userId = "user-1", string restaurantId = "rest-1")
    {
        return new Order
        {
            Id = orderId,
            UserId = userId,
            RestaurantId = restaurantId,
            Items = new List<OrderItem>
            {
                new OrderItem
                {
                    MenuItemId = "item-1",
                    MenuItemName = "Burger",
                    Quantity = 2,
                    Price = 9.99m
                }
            },
            TotalPrice = 19.98m,
            Status = OrderStatus.Pending,
            DeliveryAddress = "456 Test Ave",
            CreatedAt = DateTime.UtcNow
        };
    }

    public static CreateOrderRequest CreateTestOrderRequest(string restaurantId = "rest-1")
    {
        return new CreateOrderRequest
        {
            RestaurantId = restaurantId,
            Items = new List<OrderItemRequest>
            {
                new OrderItemRequest
                {
                    MenuItemId = "item-1",
                    Quantity = 2
                }
            },
            DeliveryAddress = "456 Test Ave"
        };
    }
}
