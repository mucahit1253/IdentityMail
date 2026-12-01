namespace IdentityMail.Entities
{
    public class UserMessageState
    {
        public int Id { get; set; }
        public int MessageId { get; set; }
        public Message Message { get; set; }
        public string UserId { get; set; }
        public AppUser User { get; set; }

        public bool IsRead { get; set; }
        public DateTime? ReadDate { get; set; }

        public bool IsStarred { get; set; }          

        public bool IsDeleted { get; set; }          
        public DateTime? DeletedDate { get; set; }   
    }
}
