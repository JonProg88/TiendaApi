namespace TiendaApi.Models.Common
{
    public class ApiResponse<T>
    {
        public bool Success { get; init; }
        public string Message { get; init; } = "";
        public T? Data { get; init; }
        public object? Errors { get; init; }

        public static ApiResponse<T> Ok(T data, string message = "") =>
            new() { Success = true, Message = message, Data = data };

        public static ApiResponse<T> Created(T data, string message = "") =>
            new() { Success = true, Message = message, Data = data };

        public static ApiResponse<T> Fail(string message, object? errors = null) =>
            new() { Success = false, Message = message, Errors = errors };
    }
}
