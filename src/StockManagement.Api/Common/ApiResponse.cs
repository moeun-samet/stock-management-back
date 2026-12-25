namespace StockManagement.Api.Common;

public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }
    public object? Errors { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    public static ApiResponse<T> Ok(T data, string message = "Success") => new()
    {
        Success = true,
        Message = message,
        Data = data
    };

    public static ApiResponse<T> Created(T data, string message = "Created successfully") => new()
    {
        Success = true,
        Message = message,
        Data = data
    };

    public static ApiResponse<T> Fail(string message, object? errors = null) => new()
    {
        Success = false,
        Message = message,
        Errors = errors
    };
}

public class ApiResponse : ApiResponse<object?>
{
    public static ApiResponse OkMessage(string message = "Success") => new()
    {
        Success = true,
        Message = message,
        Data = null
    };

    public static new ApiResponse Fail(string message, object? errors = null) => new()
    {
        Success = false,
        Message = message,
        Errors = errors
    };
}
