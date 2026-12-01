namespace IdentityMail.Entities
{
    public class Message
    {
        public int Id { get; set; }
        public string SenderId { get; set; }
        public AppUser Sender { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
        public DateTime SentDate { get; set; } = DateTime.Now;
        public bool IsDraft { get; set; }
    }
}
