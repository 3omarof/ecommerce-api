using TalabatAPI.Errors;

namespace TalabatAPI.Errors
{
    public class ApiValidationResponse : ApiResponse
    {
        public ApiValidationResponse()
        {
            Status = 400;
            Message = "Validation failed";
            IsSuccess = false;
        }
    }
}
