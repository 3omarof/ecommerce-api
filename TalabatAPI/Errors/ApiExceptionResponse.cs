namespace TalabatAPI.Errors
{
    public class ApiExceptionResponse : ApiResponse
    {
        public string? Details { get; set; }

        public static ApiExceptionResponse ServerError(string message, string? details = null) => new()
        {
            Status = 500,
            Data = null,
            Message = message,
            IsSuccess = false,
            Errors = details != null ? new[] { details } : null,
            Details = details
        };
    }
}
