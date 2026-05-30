using Microsoft.AspNetCore.Mvc;
using TalabatAPI.Errors;

namespace TalabatAPI.Controllers
{
    [Route("errors/{code}")]
    [ApiController]
    [ApiExplorerSettings(IgnoreApi = true)]
    public class ErrorsController : ControllerBase
    {
        public IActionResult Error(int code)
        {
            var message = code switch
            {
                400 => "Bad Request",
                401 => "Unauthorized",
                404 => "Resource Not Found",
                _   => "An error occurred."
            };
            return new ObjectResult(ApiResponse.Failure(code, message)) { StatusCode = code };
        }
    }
}
