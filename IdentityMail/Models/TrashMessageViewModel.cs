namespace IdentityMail.Models
{
    public class TrashMessageViewModel
    {
        public int MessageId { get; set; }
        public string SenderName { get; set; }
        public string Subject { get; set; }
        public string Preview { get; set; }
        public DateTime SentDate { get; set; }
    }
}
