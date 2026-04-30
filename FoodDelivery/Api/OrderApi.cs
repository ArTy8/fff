using FoodDelivery.Controllers;
using FoodDelivery.Models.Order;
using FoodDelivery.Shared.Responses;

namespace FoodDelivery.Api;

public static class OrderApi
{
    public static RouteGroupBuilder MapOrderApi(this RouteGroupBuilder group)
    {
        group.MapGet("/orders/{orderId}", GetOrderAsync)
            .WithName("GetOrder")
            .WithOpenApi();

        group.MapGet("/users/{userId}/orders", GetUserOrdersAsync)
            .WithName("GetUserOrders")
            .WithOpenApi();

        group.MapPost("/orders", CreateOrderAsync)
            .WithName("CreateOrder")
            .WithOpenApi();

        group.MapPut("/orders/{orderId}/status", UpdateOrderStatusAsync)
            .WithName("UpdateOrderStatus")
            .WithOpenApi();

        group.MapPost("/orders/{orderId}/assign-courier/{courierId}", AssignCourierAsync)
            .WithName("AssignCourier")
            .WithOpenApi();

        group.MapPost("/orders/{orderId}/auto-assign-courier", AutoAssignCourierAsync)
            .WithName("AutoAssignCourier")
            .WithOpenApi();

        group.MapPost("/orders/{orderId}/complete", CompleteDeliveryAsync)
            .WithName("CompleteDelivery")
            .WithOpenApi();

        return group;
    }

    private static async Task<ApiResponse<OrderDto>> GetOrderAsync(
        OrderHandler handler,
        string orderId)
    {
        try
        {
            var order = await handler.GetOrderAsync(orderId);
            var dto = MapToDto(order);
            return ApiResponse<OrderDto>.SuccessResponse(dto);
        }
        catch (Exception ex)
        {
            return ApiResponse<OrderDto>.ErrorResponse(ex.Message);
        }
    }

    private static async Task<ApiResponse<IEnumerable<OrderDto>>> GetUserOrdersAsync(
        OrderHandler handler,
        string userId)
    {
        try
        {
            var orders = await handler.GetUserOrdersAsync(userId);
            var dtos = orders.Select(MapToDto);
            return ApiResponse<IEnumerable<OrderDto>>.SuccessResponse(dtos);
        }
        catch (Exception ex)
        {
            return ApiResponse<IEnumerable<OrderDto>>.ErrorResponse(ex.Message);
        }
    }

    private static async Task<ApiResponse<OrderDto>> CreateOrderAsync(
        OrderHandler handler,
        CreateOrderRequest request,
        HttpContext context)
    {
        try
        {
            // In a real app, you'd extract userId from JWT token
            var userId = context.Request.Headers["X-User-Id"].ToString();
            if (string.IsNullOrEmpty(userId))
                userId = "user-1"; // Default for testing

            var order = await handler.CreateOrderAsync(userId, request);
            var dto = MapToDto(order);
            return ApiResponse<OrderDto>.SuccessResponse(dto, "Order created successfully");
        }
        catch (Exception ex)
        {
            return ApiResponse<OrderDto>.ErrorResponse(ex.Message);
        }
    }

    private static async Task<ApiResponse<OrderDto>> UpdateOrderStatusAsync(
        OrderHandler handler,
        string orderId,
        UpdateOrderStatusRequest request)
    {
        try
        {
            var order = await handler.UpdateOrderStatusAsync(orderId, request.Status);
            var dto = MapToDto(order);
            return ApiResponse<OrderDto>.SuccessResponse(dto, "Order status updated successfully");
        }
        catch (Exception ex)
        {
            return ApiResponse<OrderDto>.ErrorResponse(ex.Message);
        }
    }

    private static async Task<ApiResponse<OrderDto>> AssignCourierAsync(
        OrderHandler handler,
        string orderId,
        string courierId)
    {
        try
        {
            var order = await handler.AssignCourierAsync(orderId, courierId);
            var dto = MapToDto(order);
            return ApiResponse<OrderDto>.SuccessResponse(dto, "Courier assigned successfully");
        }
        catch (Exception ex)
        {
            return ApiResponse<OrderDto>.ErrorResponse(ex.Message);
        }
    }

    private static async Task<ApiResponse<OrderDto>> AutoAssignCourierAsync(
        OrderHandler handler,
        string orderId)
    {
        try
        {
            var order = await handler.AutoAssignCourierAsync(orderId);
            var dto = MapToDto(order);
            return ApiResponse<OrderDto>.SuccessResponse(dto, "Courier auto-assigned successfully");
        }
        catch (Exception ex)
        {
            return ApiResponse<OrderDto>.ErrorResponse(ex.Message);
        }
    }

    private static async Task<ApiResponse<OrderDto>> CompleteDeliveryAsync(
        OrderHandler handler,
        string orderId)
    {
        try
        {
            var order = await handler.CompleteDeliveryAsync(orderId);
            var dto = MapToDto(order);
            return ApiResponse<OrderDto>.SuccessResponse(dto, "Delivery completed successfully");
        }
        catch (Exception ex)
        {
            return ApiResponse<OrderDto>.ErrorResponse(ex.Message);
        }
    }

    private static OrderDto MapToDto(Order order)
    {
        return new OrderDto
        {
            Id = order.Id,
            RestaurantId = order.RestaurantId,
            Items = order.Items.Select(i => new OrderItemDto
            {
                MenuItemId = i.MenuItemId,
                MenuItemName = i.MenuItemName,
                Quantity = i.Quantity,
                Price = i.Price
            }).ToList(),
            TotalPrice = order.TotalPrice,
            Status = order.Status,
            CourierId = order.CourierId,
            CreatedAt = order.CreatedAt
        };
    }
}
