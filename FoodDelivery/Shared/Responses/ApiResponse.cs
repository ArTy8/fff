namespace FoodDelivery.Shared.Responses;

public enum Status
{
    Success,
    Error,
    ValidationError,
    NotFound,
    Unauthorized,
    Conflict
}

public class ApiResponse<T>
{
    public Status Status { get; set; }
    public T? Data { get; set; }
    public string? Message { get; set; }
    public IEnumerable<string>? Errors { get; set; }

    public static ApiResponse<T> SuccessResponse(T data, string message = "Operation successful")
    {
        return new ApiResponse<T>
        {
            Status = Status.Success,
            Data = data,
            Message = message
        };
    }

    public static ApiResponse<T> ErrorResponse(string message)
    {
        return new ApiResponse<T>
        {
            Status = Status.Error,
            Message = message
        };
    }

    public static ApiResponse<T> ValidationErrorResponse(IEnumerable<string> errors)
    {
        return new ApiResponse<T>
        {
            Status = Status.ValidationError,
            Errors = errors,
            Message = "Validation failed"
        };
    }

    public static ApiResponse<T> NotFoundResponse(string message)
    {
        return new ApiResponse<T>
        {
            Status = Status.NotFound,
            Message = message
        };
    }

    public static ApiResponse<T> UnauthorizedResponse(string message = "Unauthorized")
    {
        return new ApiResponse<T>
        {
            Status = Status.Unauthorized,
            Message = message
        };
    }

    public static ApiResponse<T> ConflictResponse(string message)
    {
        return new ApiResponse<T>
        {
            Status = Status.Conflict,
            Message = message
        };
    }
}
