namespace Talabat.core.Entites.Chat
{
    public class Message : BaseEntity
    {
        public string SenderId { get; set; }
        public string ReceiverId { get; set; }
        public string Content { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public bool IsRead { get; set; } = false;
        public bool IsSentBySupport { get; set; } = false;
        public Identity.AppUser? Sender { get; set; }
        public Identity.AppUser? Receiver { get; set; }
    }
}