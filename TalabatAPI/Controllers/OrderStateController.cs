using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Talabat.core.Entites.Order_Aggregate;
using Talabat.core.Services.contract;
using TalabatAPI.DTOs;
using TalabatAPI.Errors;

namespace TalabatAPI.Controllers
{
    [Route("api/orders/{id}/state")]
    [ApiController]
    [Authorize(Policy = "RequireAdminRole")]
    public class OrderStateController : ApiControllerBase
    {
        private readonly IOrderStateService _stateService;
        private readonly IMapper _mapper;

        public OrderStateController(IOrderStateService stateService, IMapper mapper)
        {
            _stateService = stateService;
            _mapper       = mapper;
        }

        [HttpPut("confirm")]
        public async Task<ActionResult<OrderToReturnDto>> Confirm(Guid id)
        {
            var result = await _stateService.ConfirmAsync(id, CurrentUserEmail);
            if (result.IsFailure) return HandleFailure(result.Error);
            return Ok(_mapper.Map<OrderToReturnDto>(result.Value));
        }

        [HttpPut("pack")]
        public async Task<ActionResult<OrderToReturnDto>> Pack(Guid id)
        {
            var result = await _stateService.MarkPackedAsync(id, CurrentUserEmail);
            if (result.IsFailure) return HandleFailure(result.Error);
            return Ok(_mapper.Map<OrderToReturnDto>(result.Value));
        }

        [HttpPut("ship")]
        public async Task<ActionResult<OrderToReturnDto>> Ship(Guid id)
        {
            var result = await _stateService.MarkShippedAsync(id, CurrentUserEmail);
            if (result.IsFailure) return HandleFailure(result.Error);
            return Ok(_mapper.Map<OrderToReturnDto>(result.Value));
        }

        [HttpPut("deliver")]
        public async Task<ActionResult<OrderToReturnDto>> Deliver(Guid id)
        {
            var result = await _stateService.MarkDeliveredAsync(id, CurrentUserEmail);
            if (result.IsFailure) return HandleFailure(result.Error);
            return Ok(_mapper.Map<OrderToReturnDto>(result.Value));
        }

        [HttpPut("refund")]
        public async Task<ActionResult<OrderToReturnDto>> Refund(Guid id, [FromBody] string? note = null)
        {
            var result = await _stateService.RefundAsync(id, CurrentUserEmail, note);
            if (result.IsFailure) return HandleFailure(result.Error);
            return Ok(_mapper.Map<OrderToReturnDto>(result.Value));
        }

        [HttpPut("fail")]
        public async Task<ActionResult<OrderToReturnDto>> Fail(Guid id)
        {
            var result = await _stateService.FailAsync(id, CurrentUserEmail);
            if (result.IsFailure) return HandleFailure(result.Error);
            return Ok(_mapper.Map<OrderToReturnDto>(result.Value));
        }
    }
}


