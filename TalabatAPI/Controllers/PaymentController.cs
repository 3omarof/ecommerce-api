using Core.Shared.Payment;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Talabat.core.Services.contract;
using TalabatAPI.Errors;

namespace TalabatAPI.Controllers.Payments
{
    [Authorize]
    [ApiController]
    [Route("api/payments")]
    public class PaymentController : ApiControllerBase
    {
        private readonly IPaymentService _paymentService;
        private readonly IOrderService _orderService;
        private readonly IPaymentHandlerService _paymentHandlerService;
        private readonly ILogger<PaymentController> _logger;

        public PaymentController(
            IPaymentService paymentService,
            IOrderService orderService,
            IPaymentHandlerService paymentHandlerService,
            ILogger<PaymentController> logger)
        {
            _paymentService = paymentService;
            _orderService = orderService;
            _logger = logger;
            _paymentHandlerService = paymentHandlerService;
        }

        [HttpGet("methods")]
        public async Task<IActionResult> GetPaymentMethods(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Loading payment methods");
            var methods = await _paymentService.GetPaymentMethods();
            if (methods == null)
            {
                _logger.LogWarning("Payment methods could not be loaded from provider");
                return StatusCode(StatusCodes.Status502BadGateway, "Unable to load payment methods from the gateway.");
            }

            return Ok(methods);
        }

        [HttpPost("create-invoice")]
        public async Task<IActionResult> CreateInvoice([FromBody] CreateOrderPaymentRequestDto requestDto, CancellationToken cancellationToken)
        {
            var userId = GetUserId();
            if (userId == null)
            {
                _logger.LogInformation($"{nameof(CreateInvoice)} {userId} is not authorized");
                return Unauthorized();
            }

            if (requestDto == null)
            {
                return BadRequest("Request body is required.");
            }

            var result = await _paymentHandlerService.InitiatePaymentAsync(
                requestDto.OrderId,
                userId.Value,
                requestDto.PaymentMethodId,
                requestDto.RedirectionUrls);

            if (result.IsFailure)
            {
                _logger.LogWarning("Payment initiation failed: {Error}", result.Error.Message);
                return BadRequest(ApiResponse.Failure(400, result.Error.Message));
            }

            var response = new
            {
                paymentUrl = result.Value.Url,
                invoiceId = result.Value.InvoiceId,
                invoiceKey = result.Value.InvoiceKey
            };

            return Ok(ApiResponse.Success(response, 200, "Payment link generated successfully."));
        }

        [HttpGet("Orders/{OrderId:guid}/status")]
        public async Task<IActionResult> GetOrderPaymentStatus(Guid orderId, CancellationToken cancellationToken)
        {
            var userId = GetUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            var result = await _orderService.GetOrderSummaryAsync(orderId, userId.Value, cancellationToken);
            if (result.IsFailure)
            {
                _logger.LogWarning("Payment initiation failed: {Error}", result.Error.Message);
                return BadRequest(ApiResponse.Failure(400, result.Error.Message));
            }

            return Ok(result.Value);
        }
    }
}