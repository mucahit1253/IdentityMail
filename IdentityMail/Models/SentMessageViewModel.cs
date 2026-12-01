namespace IdentityMail.Models
{
    public class SentMessageViewModel
    {
        public int MessageId { get; set; }
        public string RecipientName { get; set; }
        public string Subject { get; set; }
        public string Preview { get; set; }
        public DateTime SentDate { get; set; }

    }
}
