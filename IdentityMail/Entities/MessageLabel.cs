namespace IdentityMail.Entities
{
    public enum LabelType { Is, Kisisel, Onemli, Egitim, Finans, Diger }

    public class MessageLabel
    {
        public int Id { get; set; }
        public int MessageId { get; set; }
        public Message Message { get; set; }
        public string UserId { get; set; }
        public AppUser User { get; set; }
        public LabelType Label { get; set; }
    }
}
