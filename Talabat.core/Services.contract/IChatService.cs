using Talabat.core.Entites.Chat;
using Talabat.core.Shared.Pagination;
using Talabat.core.Shared.Results;

namespace Talabat.core.Services.contract
{
    public interface IChatService : IServiceMarker
    {
        Task<Result<PagedResult<ChatMessageDto>>> GetChatHistoryAsync(string senderId, string receiverId, int pageNumber = 1, int pageSize = 50);

        Task<Result<ChatMessageDto>> SaveMessageAsync(string senderId, string receiverId, string content);

        Task<Result> MarkMessageAsReadAsync(Guid messageId);

        Task<Result> MarkAllMessagesAsReadAsync(string senderId, string receiverId);

        Task<int> GetUnreadMessageCountAsync(string userId);

        Task<Result<IEnumerable<ConversationDto>>> GetConversationsAsync(string userId);

        Task<Result<bool>> ValidateRoleBasedRoutingAsync(string senderId, string receiverId);

        Task<bool> IsUserInRoleAsync(string userId, string roleName);
    }

    public class ChatMessageDto
    {
        public Guid Id { get; set; }
        public string SenderId { get; set; }
        public string SenderDisplayName { get; set; } = string.Empty;
        public string? SenderProfilePictureUrl { get; set; }
        public string ReceiverId { get; set; }
        public string ReceiverDisplayName { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }
        public bool IsRead { get; set; }
        public bool IsSentBySupport { get; set; }

        public void MaskSupportAgentName()
        {
            if (IsSentBySupport)
                SenderDisplayName = "Customer Support";
        }
    }

    public class ConversationDto
    {
        public string UserId { get; set; }
        public string DisplayName { get; set; } = string.Empty;
        public string? ProfilePictureUrl { get; set; }
        public string LastMessage { get; set; } = string.Empty;
        public DateTime LastMessageTime { get; set; }
        public int UnreadCount { get; set; }
        public bool IsUserSender { get; set; }
    }
}