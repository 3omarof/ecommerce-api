namespace Talabat.core.Services.contract
{
    public class EmailConfirmationResultDto
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
