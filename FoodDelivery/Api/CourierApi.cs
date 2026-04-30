using FoodDelivery.Controllers;
using FoodDelivery.Models.Courier;
using FoodDelivery.Shared.Responses;

namespace FoodDelivery.Api;

public static class CourierApi
{
    public static RouteGroupBuilder MapCourierApi(this RouteGroupBuilder group)
    {
        group.MapGet("/couriers", GetAllCouriersAsync)
            .WithName("GetAllCouriers")
            .WithOpenApi();

        group.MapGet("/couriers/available", GetAvailableCouriersAsync)
            .WithName("GetAvailableCouriers")
            .WithOpenApi();

        group.MapGet("/couriers/{courierId}", GetCourierAsync)
            .WithName("GetCourier")
            .WithOpenApi();

        group.MapPost("/couriers", CreateCourierAsync)
            .WithName("CreateCourier")
            .WithOpenApi();

        group.MapPut("/couriers/{courierId}/status", UpdateCourierStatusAsync)
            .WithName("UpdateCourierStatus")
            .WithOpenApi();

        group.MapPost("/couriers/{courierId}/complete-delivery", CompleteDeliveryAsync)
            .WithName("CompleteDelivery")
            .WithOpenApi();

        return group;
    }

    private static async Task<ApiResponse<IEnumerable<CourierDto>>> GetAllCouriersAsync(
        CourierHandler handler)
    {
        try
        {
            var couriers = await handler.GetAllCouriersAsync();
            var dtos = couriers.Select(MapToDto);
            return ApiResponse<IEnumerable<CourierDto>>.SuccessResponse(dtos);
        }
        catch (Exception ex)
        {
            return ApiResponse<IEnumerable<CourierDto>>.ErrorResponse(ex.Message);
        }
    }

    private static async Task<ApiResponse<IEnumerable<CourierDto>>> GetAvailableCouriersAsync(
        CourierHandler handler)
    {
        try
        {
            var couriers = await handler.GetAvailableCouriersAsync();
            var dtos = couriers.Select(MapToDto);
            return ApiResponse<IEnumerable<CourierDto>>.SuccessResponse(dtos);
        }
        catch (Exception ex)
        {
            return ApiResponse<IEnumerable<CourierDto>>.ErrorResponse(ex.Message);
        }
    }

    private static async Task<ApiResponse<CourierDto>> GetCourierAsync(
        CourierHandler handler,
        string courierId)
    {
        try
        {
            var courier = await handler.GetCourierAsync(courierId);
            var dto = MapToDto(courier);
            return ApiResponse<CourierDto>.SuccessResponse(dto);
        }
        catch (Exception ex)
        {
            return ApiResponse<CourierDto>.ErrorResponse(ex.Message);
        }
    }

    private static async Task<ApiResponse<CourierDto>> CreateCourierAsync(
        CourierHandler handler,
        CreateCourierRequest request)
    {
        try
        {
            var courier = await handler.CreateCourierAsync(request);
            var dto = MapToDto(courier);
            return ApiResponse<CourierDto>.SuccessResponse(dto, "Courier created successfully");
        }
        catch (Exception ex)
        {
            return ApiResponse<CourierDto>.ErrorResponse(ex.Message);
        }
    }

    private static async Task<ApiResponse<CourierDto>> UpdateCourierStatusAsync(
        CourierHandler handler,
        string courierId,
        CourierStatus status)
    {
        try
        {
            var courier = await handler.UpdateCourierStatusAsync(courierId, status);
            var dto = MapToDto(courier);
            return ApiResponse<CourierDto>.SuccessResponse(dto, "Courier status updated successfully");
        }
        catch (Exception ex)
        {
            return ApiResponse<CourierDto>.ErrorResponse(ex.Message);
        }
    }

    private static async Task<ApiResponse<CourierDto>> CompleteDeliveryAsync(
        CourierHandler handler,
        string courierId)
    {
        try
        {
            var courier = await handler.CompleteDeliveryAsync(courierId);
            var dto = MapToDto(courier);
            return ApiResponse<CourierDto>.SuccessResponse(dto, "Delivery completed successfully");
        }
        catch (Exception ex)
        {
            return ApiResponse<CourierDto>.ErrorResponse(ex.Message);
        }
    }

    private static CourierDto MapToDto(Courier courier)
    {
        return new CourierDto
        {
            Id = courier.Id,
            Name = courier.Name,
            Phone = courier.Phone,
            Status = courier.Status,
            CurrentOrderId = courier.CurrentOrderId,
            CompletedDeliveries = courier.CompletedDeliveries,
            Rating = courier.Rating
        };
    }
}
