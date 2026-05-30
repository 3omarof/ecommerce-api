using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Talabat.core.Entites.Chat;
using Talabat.core.Entites.Identity;
using Talabat.core.Services.contract;
using Talabat.core.Shared.Pagination;
using Talabat.core.Shared.Results;
using Talabat.Repos.Identity;

namespace Talabat.Services.Chat
{
    public class ChatService : IChatService
    {
        private readonly AppIdentityDbContext _identityDbContext;
        private readonly UserManager<AppUser> _userManager;
        private readonly ILogger<ChatService> _logger;

        public ChatService(
            AppIdentityDbContext identityDbContext,
            UserManager<AppUser> userManager,
            ILogger<ChatService> logger)
        {
            _identityDbContext = identityDbContext;
            _userManager = userManager;
            _logger = logger;
        }

        public async Task<Result<PagedResult<ChatMessageDto>>> GetChatHistoryAsync(
            string senderId,
            string receiverId,
            int pageNumber = 1,
            int pageSize = 50)
        {
            try
            {
                if (string.IsNullOrEmpty(senderId) || string.IsNullOrEmpty(receiverId))
                    return Result<PagedResult<ChatMessageDto>>.Failure(
                        new Error("InvalidIds", "Sender and receiver IDs cannot be empty"));

                if (pageNumber < 1 || pageSize < 1 || pageSize > 100)
                    return Result<PagedResult<ChatMessageDto>>.Failure(
                        new Error("InvalidPagination", "Page number must be >= 1 and page size must be between 1-100"));

                var query = _identityDbContext.Messages
                    .Where(m =>
                        (m.SenderId == senderId && m.ReceiverId == receiverId) ||
                        (m.SenderId == receiverId && m.ReceiverId == senderId))
                    .OrderBy(m => m.Timestamp)
                    .AsNoTracking();

                var totalCount = await query.CountAsync();
                var skipCount = (pageNumber - 1) * pageSize;

                var messages = await query
                    .Skip(skipCount)
                    .Take(pageSize)
                    .ToListAsync();

                var sender = await _userManager.FindByIdAsync(senderId);
                var receiver = await _userManager.FindByIdAsync(receiverId);

                if (sender == null || receiver == null)
                    return Result<PagedResult<ChatMessageDto>>.Failure(
                        new Error("UserNotFound", "One or both users not found"));

                var dtos = messages.Select(m => MapToDto(m, sender, receiver, senderId)).ToList();

                var pagedResult = new PagedResult<ChatMessageDto>(
                    pageIndex: pageNumber - 1,
                    pageSize: pageSize,
                    count: totalCount,
                    data: dtos.AsReadOnly()
                );

                _logger.LogInformation(
                    "Retrieved {Count} messages between {SenderId} and {ReceiverId}",
                    dtos.Count, senderId, receiverId);

                return Result<PagedResult<ChatMessageDto>>.Success(pagedResult);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving chat history between {SenderId} and {ReceiverId}", senderId, receiverId);
                return Result<PagedResult<ChatMessageDto>>.Failure(
                    new Error("ChatHistoryError", "Failed to retrieve chat history"));
            }
        }

        public async Task<Result<ChatMessageDto>> SaveMessageAsync(string senderId, string receiverId, string content)
        {
            try
            {
                if (string.IsNullOrEmpty(senderId) || string.IsNullOrEmpty(receiverId))
                    return Result<ChatMessageDto>.Failure(
                        new Error("InvalidIds", "Sender and receiver IDs cannot be empty"));

                if (string.IsNullOrWhiteSpace(content))
                    return Result<ChatMessageDto>.Failure(
                        new Error("EmptyContent", "Message content cannot be empty"));

                if (content.Length > 2000)
                    return Result<ChatMessageDto>.Failure(
                        new Error("ContentTooLong", "Message content cannot exceed 2000 characters"));

                if (senderId == receiverId)
                    return Result<ChatMessageDto>.Failure(
                        new Error("SameUser", "Cannot send message to yourself"));

                var sender = await _userManager.FindByIdAsync(senderId);
                var receiver = await _userManager.FindByIdAsync(receiverId);

                if (sender == null || receiver == null)
                    return Result<ChatMessageDto>.Failure(
                        new Error("UserNotFound", "Sender or receiver not found"));

                var validationResult = await ValidateRoleBasedRoutingAsync(senderId, receiverId);
                if (!validationResult.IsSuccess)
                {
                    _logger.LogWarning(
                        "Role-based routing validation failed for sender {SenderEmail} to receiver {ReceiverEmail}: {Error}",
                        sender.Email ?? sender.UserName,
                        receiver.Email ?? receiver.UserName,
                        validationResult.Error?.Message);
                    return Result<ChatMessageDto>.Failure(validationResult.Error);
                }

                var isSentBySupport = await IsUserInRoleAsync(senderId, "Support");

                var message = new Message
                {
                    Id = Guid.NewGuid(),
                    SenderId = senderId,
                    ReceiverId = receiverId,
                    Content = content.Trim(),
                    Timestamp = DateTime.UtcNow,
                    IsRead = false,
                    IsSentBySupport = isSentBySupport
                };

                _identityDbContext.Messages.Add(message);
                await _identityDbContext.SaveChangesAsync();

                var dto = MapToDto(message, sender, receiver, senderId);

                _logger.LogInformation(
                    "Message saved - Sender: {SenderEmail}, Receiver: {ReceiverEmail}, MessageId: {MessageId}, IsSentBySupport: {IsSentBySupport}",
                    sender.Email ?? sender.UserName,
                    receiver.Email ?? receiver.UserName,
                    message.Id,
                    isSentBySupport);

                return Result<ChatMessageDto>.Success(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving message from {SenderId} to {ReceiverId}", senderId, receiverId);
                return Result<ChatMessageDto>.Failure(
                    new Error("SaveMessageError", "Failed to save message"));
            }
        }

        public async Task<Result> MarkMessageAsReadAsync(Guid messageId)
        {
            try
            {
                if (messageId == Guid.Empty)
                    return Result.Failure(new Error("InvalidId", "Message ID cannot be empty"));

                var message = await _identityDbContext.Messages.FindAsync(messageId);
                if (message == null)
                    return Result.Failure(new Error("MessageNotFound", "Message not found"));

                if (message.IsRead)
                    return Result.Success();

                message.IsRead = true;
                _identityDbContext.Messages.Update(message);
                await _identityDbContext.SaveChangesAsync();

                _logger.LogInformation("Message {MessageId} marked as read", messageId);

                return Result.Success();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error marking message {MessageId} as read", messageId);
                return Result.Failure(new Error("MarkAsReadError", "Failed to mark message as read"));
            }
        }

        public async Task<Result> MarkAllMessagesAsReadAsync(string senderId, string receiverId)
        {
            try
            {
                if (string.IsNullOrEmpty(senderId) || string.IsNullOrEmpty(receiverId))
                    return Result.Failure(new Error("InvalidIds", "Sender and receiver IDs cannot be empty"));

                var messages = await _identityDbContext.Messages
                    .Where(m => m.SenderId == senderId && m.ReceiverId == receiverId && !m.IsRead)
                    .ToListAsync();

                if (messages.Count == 0)
                    return Result.Success();

                foreach (var message in messages)
                {
                    message.IsRead = true;
                }

                _identityDbContext.Messages.UpdateRange(messages);
                await _identityDbContext.SaveChangesAsync();

                _logger.LogInformation(
                    "Marked {Count} messages from {SenderId} to {ReceiverId} as read",
                    messages.Count, senderId, receiverId);

                return Result.Success();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error marking all messages from {SenderId} to {ReceiverId} as read", senderId, receiverId);
                return Result.Failure(new Error("MarkAllAsReadError", "Failed to mark all messages as read"));
            }
        }

        public async Task<int> GetUnreadMessageCountAsync(string userId)
        {
            try
            {
                if (string.IsNullOrEmpty(userId))
                    return 0;

                return await _identityDbContext.Messages
                    .Where(m => m.ReceiverId == userId && !m.IsRead)
                    .CountAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting unread message count for user {UserId}", userId);
                return 0;
            }
        }

        public async Task<Result<IEnumerable<ConversationDto>>> GetConversationsAsync(string userId)
        {
            try
            {
                if (string.IsNullOrEmpty(userId))
                    return Result<IEnumerable<ConversationDto>>.Failure(
                        new Error("InvalidId", "User ID cannot be empty"));

                var conversations = new Dictionary<string, ConversationDto>();

                var sentGrouped = await _identityDbContext.Messages
                    .Where(m => m.SenderId == userId)
                    .GroupBy(m => m.ReceiverId)
                    .Select(g => new
                    {
                        UserId = g.Key,
                        LastMessage = g.OrderByDescending(m => m.Timestamp).First()
                    })
                    .ToListAsync();

                var receivedGrouped = await _identityDbContext.Messages
                    .Where(m => m.ReceiverId == userId)
                    .GroupBy(m => m.SenderId)
                    .Select(g => new
                    {
                        UserId = g.Key,
                        LastMessage = g.OrderByDescending(m => m.Timestamp).First()
                    })
                    .ToListAsync();

                var allConversations = sentGrouped.Concat(receivedGrouped)
                    .GroupBy(c => c.UserId)
                    .Select(g => new
                    {
                        UserId = g.Key,
                        LastMessage = g.SelectMany(x => new[] { x.LastMessage })
                            .OrderByDescending(m => m.Timestamp)
                            .First()
                    })
                    .ToList();

                var userIds = allConversations.Select(c => c.UserId).Distinct().ToList();
                var users = await _userManager.Users
                    .Where(u => userIds.Contains(u.Id))
                    .ToDictionaryAsync(u => u.Id, u => u);

                var result = new List<ConversationDto>();

                foreach (var conv in allConversations)
                {
                    if (users.TryGetValue(conv.UserId, out var otherUser))
                    {
                        var unreadCount = await _identityDbContext.Messages
                            .Where(m => m.SenderId == conv.UserId && m.ReceiverId == userId && !m.IsRead)
                            .CountAsync();

                        result.Add(new ConversationDto
                        {
                            UserId = conv.UserId,
                            DisplayName = otherUser.DisplayName,
                            ProfilePictureUrl = otherUser.ProfilePictureUrl,
                            LastMessage = conv.LastMessage.Content.Length > 50
                                ? conv.LastMessage.Content.Substring(0, 50) + "..."
                                : conv.LastMessage.Content,
                            LastMessageTime = conv.LastMessage.Timestamp,
                            UnreadCount = unreadCount,
                            IsUserSender = conv.LastMessage.SenderId == userId
                        });
                    }
                }

                var ordered = result.OrderByDescending(c => c.LastMessageTime).ToList();

                _logger.LogInformation("Retrieved {Count} conversations for user {UserId}", ordered.Count, userId);

                return Result<IEnumerable<ConversationDto>>.Success(ordered);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting conversations for user {UserId}", userId);
                return Result<IEnumerable<ConversationDto>>.Failure(
                    new Error("ConversationsError", "Failed to retrieve conversations"));
            }
        }

        public async Task<Result<bool>> ValidateRoleBasedRoutingAsync(string senderId, string receiverId)
        {
            try
            {
                var senderIsSupport = await IsUserInRoleAsync(senderId, "Support");
                var receiverIsSupport = await IsUserInRoleAsync(receiverId, "Support");

                var sender = await _userManager.FindByIdAsync(senderId);
                var receiver = await _userManager.FindByIdAsync(receiverId);

                if (senderIsSupport && receiverIsSupport)
                {
                    _logger.LogWarning(
                        "Message validation failed - Both users are Support agents. Sender: {SenderEmail}, Receiver: {ReceiverEmail}",
                        sender?.Email ?? sender?.UserName ?? "Unknown",
                        receiver?.Email ?? receiver?.UserName ?? "Unknown");
                    return Result<bool>.Failure(
                        new Error("InvalidRouting", "Support agents cannot message other Support agents"));
                }

                if (!senderIsSupport && !receiverIsSupport)
                {
                    _logger.LogWarning(
                        "Message validation failed - Both users are Customers. Sender: {SenderEmail}, Receiver: {ReceiverEmail}",
                        sender?.Email ?? sender?.UserName ?? "Unknown",
                        receiver?.Email ?? receiver?.UserName ?? "Unknown");
                    return Result<bool>.Failure(
                        new Error("InvalidRouting", "Customers cannot message other Customers"));
                }

                _logger.LogInformation(
                    "Message routing validated successfully - Sender: {SenderEmail} (Support: {SenderIsSupport}), Receiver: {ReceiverEmail} (Support: {ReceiverIsSupport})",
                    sender?.Email ?? sender?.UserName ?? "Unknown",
                    senderIsSupport,
                    receiver?.Email ?? receiver?.UserName ?? "Unknown",
                    receiverIsSupport);

                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error validating role-based routing for sender {SenderId} to receiver {ReceiverId}", senderId, receiverId);
                return Result<bool>.Failure(
                    new Error("RoutingValidationError", "Failed to validate message routing"));
            }
        }

        public async Task<bool> IsUserInRoleAsync(string userId, string roleName)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(userId);

                if (user == null)
                    return false;

                return await _userManager.IsInRoleAsync(user, roleName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking if user {UserId} is in role {RoleName}", userId, roleName);
                return false;
            }
        }

        private ChatMessageDto MapToDto(Message message, AppUser sender, AppUser receiver, string currentUserId)
        {
            var dto = new ChatMessageDto
            {
                Id = message.Id,
                SenderId = message.SenderId,
                SenderDisplayName = sender?.DisplayName ?? "Unknown User",
                SenderProfilePictureUrl = sender?.ProfilePictureUrl,
                ReceiverId = message.ReceiverId,
                ReceiverDisplayName = receiver?.DisplayName ?? "Unknown User",
                Content = message.Content,
                Timestamp = message.Timestamp,
                IsRead = message.IsRead,
                IsSentBySupport = message.IsSentBySupport
            };

            if (message.IsSentBySupport && message.ReceiverId == currentUserId)
                dto.MaskSupportAgentName();

            return dto;
        }
    }
}