using FoodDelivery.Models.Courier;
using FoodDelivery.Shared.Exceptions;

namespace FoodDelivery.Controllers;

public class CourierHandler
{
    private readonly ICourierClient _client;

    public CourierHandler(ICourierClient client)
    {
        _client = client;
    }

    public async Task<Courier> GetCourierAsync(string courierId)
    {
        if (string.IsNullOrEmpty(courierId))
            throw new ValidationException("Courier ID cannot be empty");

        return await _client.GetCourierByIdAsync(courierId);
    }

    public async Task<IEnumerable<Courier>> GetAllCouriersAsync()
    {
        return await _client.GetAllCouriersAsync();
    }

    public async Task<IEnumerable<Courier>> GetAvailableCouriersAsync()
    {
        return await _client.GetAvailableCouriersAsync();
    }

    public async Task<Courier> CreateCourierAsync(CreateCourierRequest request)
    {
        if (string.IsNullOrEmpty(request.Name))
            throw new ValidationException("Courier name is required");
        if (string.IsNullOrEmpty(request.Phone))
            throw new ValidationException("Courier phone is required");

        var courier = new Courier
        {
            Name = request.Name,
            Phone = request.Phone
        };

        return await _client.CreateCourierAsync(courier);
    }

    public async Task<Courier> UpdateCourierStatusAsync(string courierId, CourierStatus status)
    {
        if (string.IsNullOrEmpty(courierId))
            throw new ValidationException("Courier ID cannot be empty");

        return await _client.UpdateCourierStatusAsync(courierId, status);
    }

    public async Task<Courier> AssignOrderAsync(string courierId, string orderId)
    {
        if (string.IsNullOrEmpty(courierId))
            throw new ValidationException("Courier ID cannot be empty");
        if (string.IsNullOrEmpty(orderId))
            throw new ValidationException("Order ID cannot be empty");

        return await _client.AssignOrderToCourierAsync(courierId, orderId);
    }

    public async Task<Courier> CompleteDeliveryAsync(string courierId)
    {
        if (string.IsNullOrEmpty(courierId))
            throw new ValidationException("Courier ID cannot be empty");

        return await _client.CompleteDeliveryAsync(courierId);
    }
}
