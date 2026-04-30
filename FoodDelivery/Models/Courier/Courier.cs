namespace FoodDelivery.Models.Courier;

public enum CourierStatus
{
    Available,
    Busy,
    Offline
}

public class Courier
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public CourierStatus Status { get; set; } = CourierStatus.Available;
    public string? CurrentOrderId { get; set; }
    public int CompletedDeliveries { get; set; }
    public decimal Rating { get; set; } = 5m;
}

public class CourierDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public CourierStatus Status { get; set; }
    public string? CurrentOrderId { get; set; }
    public int CompletedDeliveries { get; set; }
    public decimal Rating { get; set; }
}

public class CreateCourierRequest
{
    public string Name { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
}

public class AssignOrderRequest
{
    public string OrderId { get; set; } = string.Empty;
}
