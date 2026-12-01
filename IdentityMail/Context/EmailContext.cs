using IdentityMail.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace IdentityMail.Context
{
    public class EmailContext:IdentityDbContext<AppUser>
    {
        public EmailContext(DbContextOptions<EmailContext> options):base(options)
        {
            
        }
        public DbSet<EmailVerificationCode>  EmailVerificationCodes { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<MessageLabel> MessageLabels { get; set; }
        public DbSet<MessageRecipient> MessageRecipients { get; set; }
        public DbSet<UserMessageState>UserMessageStates { get; set; }
        public DbSet<PasswordResetCode> PasswordResetCodes { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.Entity<MessageLabel>()
            .HasOne(ml => ml.User)
            .WithMany()
            .HasForeignKey(ml => ml.UserId)
            .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<UserMessageState>()
                .HasOne(s => s.User)
                .WithMany()
                .HasForeignKey(s => s.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<MessageRecipient>()
                .HasOne(r => r.Recipient)
                .WithMany()
                .HasForeignKey(r => r.RecipientId)
                .OnDelete(DeleteBehavior.NoAction);
        }

    }
}
