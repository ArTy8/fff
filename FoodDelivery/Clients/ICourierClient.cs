using FoodDelivery.Models.Courier;
using FoodDelivery.Shared.Exceptions;

namespace FoodDelivery.Clients;

public interface ICourierClient
{
    Task<Courier> GetCourierByIdAsync(string id);
    Task<IEnumerable<Courier>> GetAllCouriersAsync();
    Task<IEnumerable<Courier>> GetAvailableCouriersAsync();
    Task<Courier> CreateCourierAsync(Courier courier);
    Task<Courier> UpdateCourierStatusAsync(string courierId, CourierStatus status);
    Task<Courier> AssignOrderToCourierAsync(string courierId, string orderId);
    Task<Courier> CompleteDeliveryAsync(string courierId);
}

public class CourierClient : ICourierClient
{
    private readonly List<Courier> _couriers = new();

    public CourierClient()
    {
        InitializeSampleData();
    }

    public Task<Courier> GetCourierByIdAsync(string id)
    {
        var courier = _couriers.FirstOrDefault(c => c.Id == id);
        if (courier is null)
            throw new NotFoundException($"Courier with id {id} not found");
        return Task.FromResult(courier);
    }

    public Task<IEnumerable<Courier>> GetAllCouriersAsync()
    {
        return Task.FromResult(_couriers.AsEnumerable());
    }

    public Task<IEnumerable<Courier>> GetAvailableCouriersAsync()
    {
        return Task.FromResult(
            _couriers.Where(c => c.Status == CourierStatus.Available).AsEnumerable()
        );
    }

    public Task<Courier> CreateCourierAsync(Courier courier)
    {
        _couriers.Add(courier);
        return Task.FromResult(courier);
    }

    public Task<Courier> UpdateCourierStatusAsync(string courierId, CourierStatus status)
    {
        var courier = _couriers.FirstOrDefault(c => c.Id == courierId);
        if (courier is null)
            throw new NotFoundException($"Courier with id {courierId} not found");

        courier.Status = status;
        return Task.FromResult(courier);
    }

    public Task<Courier> AssignOrderToCourierAsync(string courierId, string orderId)
    {
        var courier = _couriers.FirstOrDefault(c => c.Id == courierId);
        if (courier is null)
            throw new NotFoundException($"Courier with id {courierId} not found");

        if (courier.Status != CourierStatus.Available)
            throw new ConflictException($"Courier is not available (current status: {courier.Status})");

        courier.CurrentOrderId = orderId;
        courier.Status = CourierStatus.Busy;
        return Task.FromResult(courier);
    }

    public Task<Courier> CompleteDeliveryAsync(string courierId)
    {
        var courier = _couriers.FirstOrDefault(c => c.Id == courierId);
        if (courier is null)
            throw new NotFoundException($"Courier with id {courierId} not found");

        courier.CurrentOrderId = null;
        courier.Status = CourierStatus.Available;
        courier.CompletedDeliveries++;
        return Task.FromResult(courier);
    }

    private void InitializeSampleData()
    {
        var courier1 = new Courier
        {
            Id = "courier-1",
            Name = "John Doe",
            Phone = "+1234567890",
            Status = CourierStatus.Available,
            CompletedDeliveries = 42
        };

        var courier2 = new Courier
        {
            Id = "courier-2",
            Name = "Jane Smith",
            Phone = "+0987654321",
            Status = CourierStatus.Available,
            CompletedDeliveries = 35
        };

        _couriers.Add(courier1);
        _couriers.Add(courier2);
    }
}
