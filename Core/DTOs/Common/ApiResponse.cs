namespace XcmTriple.Core.DTOs.Common;

public class ApiResponse<T>
{
    public bool Success { get; set; }
    public T? Data { get; set; }
    public string? ErrorCode { get; set; }
    public string? ErrorMessage { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    public static ApiResponse<T> Ok(T data) => new() { Success = true, Data = data };
    public static ApiResponse<T> Fail(string errorCode, string message) => new() { Success = false, ErrorCode = errorCode, ErrorMessage = message };
}

public class ApiResponse : ApiResponse<object>
{
    public new static ApiResponse Ok() => new() { Success = true };
    public new static ApiResponse Fail(string errorCode, string message) => new() { Success = false, ErrorCode = errorCode, ErrorMessage = message };
}