using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;
using Talabat.core.Services.contract;

namespace TalabatAPI.Hubs
{
    [Authorize]
    public class ChatHub : Hub
    {
        private readonly IChatService _chatService;
        private readonly ILogger<ChatHub> _logger;

        public ChatHub(IChatService chatService, ILogger<ChatHub> logger)
        {
            _chatService = chatService;
            _logger = logger;
        }

        public override async Task OnConnectedAsync()
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
            {
                throw new HubException("User ID not found in claims");
            }

            await Groups.AddToGroupAsync(Context.ConnectionId, userId);

            _logger.LogInformation(
                "User {UserId} connected to chat hub with connection ID {ConnectionId}",
                userId, Context.ConnectionId);

            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var userId = GetUserId();
            _logger.LogInformation(
                "User {UserId} disconnected from chat hub with connection ID {ConnectionId}",
                userId, Context.ConnectionId);

            if (exception != null)
            {
                _logger.LogError(exception, "Chat hub disconnection error for user {UserId}", userId);
            }

            await base.OnDisconnectedAsync(exception);
        }

        public async Task SendMessage(string receiverId, string content)
        {
            var senderId = GetUserId();
            if (string.IsNullOrEmpty(senderId))
            {
                throw new HubException("User ID not found in claims");
            }

            if (string.IsNullOrWhiteSpace(receiverId))
            {
                throw new HubException("Invalid receiver ID format");
            }

            if (string.IsNullOrWhiteSpace(content))
            {
                throw new HubException("Message content cannot be empty");
            }

            if (content.Length > 2000)
            {
                throw new HubException("Message content cannot exceed 2000 characters");
            }

            var routingValidation = await _chatService.ValidateRoleBasedRoutingAsync(senderId, receiverId);
            if (!routingValidation.IsSuccess)
            {
                _logger.LogWarning(
                    "Role validation rejected message attempt. Sender: {SenderId}, Receiver: {ReceiverId}, Reason: {ErrorMessage}",
                    senderId, receiverId, routingValidation.Error?.Message);
                throw new HubException(routingValidation.Error?.Message ?? "Invalid message routing");
            }

            try
            {
                var result = await _chatService.SaveMessageAsync(senderId, receiverId, content);

                if (!result.IsSuccess)
                {
                    _logger.LogWarning(
                        "Failed to save message from {SenderId} to {ReceiverId}: {Error}",
                        senderId, receiverId, result.Error?.Message);
                    throw new HubException(result.Error?.Message ?? "Failed to save message");
                }

                var messageDto = result.Value;

                await Clients.User(receiverId).SendAsync("ReceiveMessage", messageDto);

                await Clients.Caller.SendAsync("MessageSent", messageDto);

                _logger.LogInformation(
                    "Message sent from {SenderId} to {ReceiverId} with ID {MessageId}",
                    senderId, receiverId, messageDto.Id);
            }
            catch (HubException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending message from {SenderId} to {ReceiverId}", senderId, receiverId);
                throw new HubException("An error occurred while sending the message");
            }
        }

        public async Task NotifyTyping(string receiverId)
        {
            var senderId = GetUserId();
            if (string.IsNullOrEmpty(senderId))
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(receiverId))
            {
                return;
            }

            try
            {
                await Clients.User(receiverId).SendAsync("UserTyping", senderId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error notifying typing from {SenderId} to {ReceiverId}", senderId, receiverId);
            }
        }

        public async Task MarkMessageAsRead(string messageId)
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId) || !Guid.TryParse(messageId, out var messageIdGuid))
            {
                return;
            }

            try
            {
                var result = await _chatService.MarkMessageAsReadAsync(messageIdGuid);

                if (result.IsSuccess)
                {
                    await Clients.All.SendAsync("MessageRead", messageId);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error marking message {MessageId} as read", messageId);
            }
        }

        public async Task MarkAllMessagesAsRead(string senderId)
        {
            var currentUserId = GetUserId();
            if (string.IsNullOrEmpty(currentUserId) || string.IsNullOrWhiteSpace(senderId))
            {
                return;
            }

            try
            {
                var result = await _chatService.MarkAllMessagesAsReadAsync(senderId, currentUserId);

                if (result.IsSuccess)
                {
                    await Clients.User(senderId).SendAsync("AllMessagesRead", currentUserId);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error marking all messages from {SenderId} as read", senderId);
            }
        }

        public async Task<int> GetUnreadCount()
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
            {
                return 0;
            }

            try
            {
                return await _chatService.GetUnreadMessageCountAsync(userId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting unread count for user {UserId}", userId);
                return 0;
            }
        }

        private string GetUserId()
        {
            var userIdValue = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value
                           ?? Context.User?.FindFirst("sub")?.Value
                           ?? Context.User?.FindFirst("userId")?.Value;

            return userIdValue ?? string.Empty;
        }
    }
}