namespace IdentityMail.Models
{
    public class NotificationItemViewModel
    {
        public int MessageId { get; set; }
        public string SenderName { get; set; }
        public string Subject { get; set; }
        public DateTime SentDate { get; set; }
    }

    public class NotificationsViewModel
    {
        public int UnreadCount { get; set; }
        public List<NotificationItemViewModel> Items { get; set; } = new();
    }
}
