using AutoMapper;
using core.Shared.Payment;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Talabat.core.Entites.Order_Aggregate;
using Talabat.core.Services.contract;
using Talabat.core.Shared.Requests;
using TalabatAPI.DTOs;
using TalabatAPI.Errors;

namespace TalabatAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class OrdersController : ApiControllerBase
    {
        private readonly IOrderService _orderService;

        private readonly IMapper _mapper;

        public OrdersController(IOrderService orderService, IMapper mapper)
        {
            _orderService = orderService;

            _mapper = mapper;
        }

        [HttpPost]
        public async Task<ActionResult<OrderToReturnDto>> CreateOrder(OrderDto orderDto)
        {
            var address = _mapper.Map<AddressDto, Address>(orderDto.ShippingAddress);
            var userId = GetUserId();
            if (userId == null)
                return Unauthorized(ApiResponse.Failure(401, "User is not authenticated."));

            var userEmail = CurrentUserEmail;
            if (string.IsNullOrWhiteSpace(userEmail))
                return Unauthorized(ApiResponse.Failure(401, "User email is not available."));

            var paymentType = orderDto.IsOnlinePayment ? PaymentType.Online : PaymentType.Cash;
            var paymentMethodType = orderDto.IsOnlinePayment && orderDto.PaymentMethodType != PaymentMethod.None
                ? (PaymentMethod?)orderDto.PaymentMethodType
                : null;

            var request = new CreateOrderRequest
            {
                UserId = userId.Value,
                BasketId = orderDto.BasketId,
                DeliveryMethodId = orderDto.DeliveryMethodId,
                ShippingAddress = address,
                PaymentType = paymentType,
                PaymentMethodType = paymentMethodType,
                UserEmail = userEmail
            };

            var orderResult = await _orderService.CreateOrderAsync(request);

            if (orderResult.IsFailure)
                return HandleFailure(orderResult.Error);

            var order = orderResult.Value;
            var returnDto = _mapper.Map<Order, OrderToReturnDto>(order);

            return Ok(returnDto);
        }

        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<OrderToReturnDto>>> GetOrdersForUser()
        {
            var userId = GetUserId();
            if (userId == null)
                return Unauthorized(ApiResponse.Failure(401, "User is not authenticated."));
            var ordersResult = await _orderService.GetOrdersForUserAsync(userId.Value);

            if (ordersResult.IsFailure)
                return HandleFailure(ordersResult.Error);

            return Ok(_mapper.Map<IReadOnlyList<Order>, IReadOnlyList<OrderToReturnDto>>(ordersResult.Value));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<OrderToReturnDto>> GetOrderByIdForUser(Guid id)
        {
            var userId = GetUserId();
            if (userId == null)
            {
                return Unauthorized(ApiResponse.Failure(401, "User is not authenticated."));
            }
            var orderResult = await _orderService.GetOrderByIdForUserAsync(id, userId.Value);

            if (orderResult.IsFailure)
                return HandleFailure(orderResult.Error);

            if (orderResult.Value == null)
                return NotFound(ApiResponse.Failure(404, "Order not found."));

            return Ok(_mapper.Map<Order, OrderToReturnDto>(orderResult.Value));
        }

        [HttpGet("deliveryMethods")]
        public async Task<ActionResult<IReadOnlyList<DeliveryMethod>>> GetDeliveryMethods()
        {
            var userId = GetUserId();
            if (userId == null)
            {
                return Unauthorized(ApiResponse.Failure(401, "User is not authenticated."));
            }
            var methodsResult = await _orderService.GetDeliveryMethodsAsync();
            if (methodsResult.IsFailure)
                return HandleFailure(methodsResult.Error);

            return Ok(methodsResult.Value);
        }

        [HttpPut("{id}/cancel")]
        public async Task<ActionResult<OrderToReturnDto>> CancelOrder(Guid id)
        {
            var userId = GetUserId();
            if (userId == null)
            {
                return Unauthorized(ApiResponse.Failure(401, "User is not authenticated."));
            }
            var orderResult = await _orderService.CancelOrderAsync(id, userId.Value);

            if (orderResult.IsFailure)
                return HandleFailure(orderResult.Error);

            return Ok(_mapper.Map<Order, OrderToReturnDto>(orderResult.Value));
        }
    }
}