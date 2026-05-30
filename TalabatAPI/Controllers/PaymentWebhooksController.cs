using Core.Shared.Payment;
using Microsoft.AspNetCore.Mvc;
using Talabat.core.Services.contract;
using TalabatAPI.Errors;

namespace TalabatAPI.Controllers
{
    [Route("api/payments")]
    [ApiController]
    public class PaymentWebhooksController : ControllerBase
    {
        private readonly IPaymentWebhookService _webhookService;
        private readonly ILogger<PaymentWebhooksController> _logger;

        public PaymentWebhooksController(IPaymentWebhookService webhookService, ILogger<PaymentWebhooksController> logger)
        {
            _webhookService = webhookService;
            _logger = logger;
        }

        [HttpPost("fawaterk")]
        public async Task<IActionResult> HandlePaymentSuccess([FromBody] WebHookModel webhook)
        {
            if (webhook == null)
                return BadRequest(ApiResponse.Failure(400, "Webhook data is required."));

            var result = await _webhookService.HandleSuccessWebhookAsync(webhook);

            if (result.IsFailure)
            {
                _logger.LogWarning("Failed to process success webhook for invoice {Invoice}", webhook.InvoiceId);
                return BadRequest(ApiResponse.Failure(400, result.Error.Message));
            }

            return Ok(ApiResponse.Success(null, 200, "Webhook processed successfully."));
        }

        [HttpPost("failed")]
        public async Task<IActionResult> HandlePaymentFailure([FromBody] FaliledWebHook webhook)
        {
            if (webhook == null)
                return BadRequest(ApiResponse.Failure(400, "Webhook data is required."));

            var result = await _webhookService.HandleFailedWebhookAsync(webhook);

            if (result.IsFailure)
            {
                _logger.LogWarning("Failed to process failure webhook for invoice {Invoice}", webhook.InvoiceId);
                return BadRequest(ApiResponse.Failure(400, result.Error.Message));
            }

            return Ok(ApiResponse.Success(null, 200, "Webhook processed successfully."));
        }

        [HttpPost("cancel")]
        public async Task<IActionResult> HandlePaymentCancel([FromBody] CancelTransactionModel webhook)
        {
            if (webhook == null)
                return BadRequest(ApiResponse.Failure(400, "Webhook data is required."));

            var result = await _webhookService.HandleCancelledWebhookAsync(webhook);

            if (result.IsFailure)
            {
                _logger.LogWarning("Failed to process cancel webhook for invoice {Invoice}", webhook.ReferenceId);
                return BadRequest(ApiResponse.Failure(400, result.Error.Message));
            }

            return Ok(ApiResponse.Success(null, 200, "Webhook processed successfully."));
        }
    }
}