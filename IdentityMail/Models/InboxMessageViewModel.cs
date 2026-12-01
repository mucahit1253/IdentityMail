public class InboxMessageViewModel
{
    public int MessageId { get; set; }
    public string SenderName { get; set; }
    public string SenderInitials { get; set; }
    public string AvatarClass { get; set; }   
    public string Subject { get; set; }
    public string Preview { get; set; }
    public DateTime SentDate { get; set; }
    public bool IsRead { get; set; }
    public bool IsStarred { get; set; }
}