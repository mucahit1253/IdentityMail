using IdentityMail.Entities;

namespace IdentityMail.Models
{
    public class ComposeViewModel
    {
        public string RecipientEmail { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
        public int MessageId { get; set; }
        public string? CcEmail { get; set; }
        public string? BccEmail { get; set; }
        public LabelType? Label { get; set; }
    }
}
