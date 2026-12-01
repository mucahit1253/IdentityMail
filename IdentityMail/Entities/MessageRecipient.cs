namespace IdentityMail.Entities
{
    public enum RecipientType { To, Cc, Bcc }
    public class MessageRecipient
    {
        public int Id { get; set; }
        public int MessageId { get; set; }
        public Message Message { get; set; }
        public string RecipientId { get; set; }
        public AppUser Recipient { get; set; }
        public RecipientType Type { get; set; }
    }
}
