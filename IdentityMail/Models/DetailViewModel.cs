using IdentityMail.Entities;

namespace IdentityMail.Models
{
    public class DetailViewModel
    {
        public int MessageId { get; set; }
        public string SenderName { get; set; }
        public string SenderEmail { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
        public DateTime SentDate { get; set; }
        public bool IsStarred { get; set; }
        public LabelType? CurrentLabel { get; set; }
    }
}
