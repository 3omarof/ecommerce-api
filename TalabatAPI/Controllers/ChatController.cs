using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Talabat.core.Services.contract;
using TalabatAPI.Errors;

namespace TalabatAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ChatController : ApiControllerBase
    {
        private readonly IChatService _chatService;

        public ChatController(IChatService chatService)
        {
            _chatService = chatService;
        }

      
        [HttpGet("history/{otherUserId}")]
        public async Task<IActionResult> GetChatHistory(
            string otherUserId,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 50)
        {
            var currentUserId = GetUserId();
            if (currentUserId == null)
            {
                return Unauthorized(ApiResponse.Failure(401, "User is not authenticated."));
            }

            if (currentUserId.Value.ToString() == otherUserId)
            {
                return BadRequest(ApiResponse.Failure(400, "Cannot chat with yourself."));
            }

            var result = await _chatService.GetChatHistoryAsync(
                currentUserId.Value.ToString(), 
                otherUserId, 
                pageNumber, 
                pageSize);

            if (!result.IsSuccess)
            {
                return HandleFailure(result.Error!);
            }

            return Ok(result.Value, $"Retrieved {result.Value.Data.Count()} messages.");
        }


        [HttpGet("conversations")]
        public async Task<IActionResult> GetConversations()
        {
            var currentUserId = GetUserId();
            if (currentUserId == null)
            {
                return Unauthorized(ApiResponse.Failure(401, "User is not authenticated."));
            }

            var result = await _chatService.GetConversationsAsync(currentUserId.Value.ToString());

            if (!result.IsSuccess)
            {
                return HandleFailure(result.Error!);
            }

            return Ok(result.Value, $"Retrieved {result.Value.Count()} conversations.");
        }

        [HttpGet("unread-count")]
        public async Task<IActionResult> GetUnreadCount()
        {
            var currentUserId = GetUserId();
            if (currentUserId == null)
            {
                return Unauthorized(ApiResponse.Failure(401, "User is not authenticated."));
            }

            var unreadCount = await _chatService.GetUnreadMessageCountAsync(currentUserId.Value.ToString());
            return Ok(unreadCount, "Unread message count retrieved successfully.");
        }

        
        [HttpPost("mark-as-read/{senderId}")]
        public async Task<IActionResult> MarkAllAsRead(string senderId)
        {
            var currentUserId = GetUserId();
            if (currentUserId == null)
            {
                return Unauthorized(ApiResponse.Failure(401, "User is not authenticated."));
            }

            var result = await _chatService.MarkAllMessagesAsReadAsync(senderId, currentUserId.Value.ToString());

            if (!result.IsSuccess)
            {
                return HandleFailure(result.Error!);
            }

            return Ok("All messages marked as read.");
        }
    }
}
