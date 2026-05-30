using System.Text.Json.Serialization;

namespace TalabatAPI.Errors
{
    public class ApiResponse
    {
        public int Status { get; set; }
        public object? Data { get; set; }
        public string? Message { get; set; }
        public bool IsSuccess { get; set; }
        public string[]? Errors { get; set; }

        public static ApiResponse Success(object? data, int status, string message) => new()
        {
            Status = status,
            Data = data,
            Message = message,
            IsSuccess = true,
            Errors = null
        };

        public static ApiResponse Success(int status, object? data, string message) => new()
        {
            Status = status,
            Data = data,
            Message = message,
            IsSuccess = true,
            Errors = null
        };

        public static ApiResponse Failure(int status, string message, string[]? errors = null) => new()
        {
            Status = status,
            Data = null,
            Message = message,
            IsSuccess = false,
            Errors = errors
        };

        public static ApiResponse Failure(int status, string message, string error) =>
            Failure(status, message, new[] { error });
    }
}
