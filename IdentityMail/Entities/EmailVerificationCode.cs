namespace IdentityMail.Entities
{
   
    public class EmailVerificationCode
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public AppUser User { get; set; }

        public string Code { get; set; }           
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime ExpiryDate { get; set; }     
        public bool IsUsed { get; set; }
    }
}
