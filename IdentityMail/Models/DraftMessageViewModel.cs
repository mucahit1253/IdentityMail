namespace IdentityMail.Models
{
    public class DraftMessageViewModel
    {
        public int MessageId { get; set; }
        public string Subject { get; set; }
        public string Preview { get; set; }
        public DateTime SavedDate { get; set; }
    }
}
