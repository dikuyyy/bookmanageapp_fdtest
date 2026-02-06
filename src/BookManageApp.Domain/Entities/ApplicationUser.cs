using System.Collections;
using Microsoft.AspNetCore.Identity;


namespace BookManageApp.Domain.Entities;

public class ApplicationUser : IdentityUser<Guid>
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public string FullName => $"{FirstName} {LastName}".Trim();
    public virtual ICollection<Book>? Books { get; set; }
    public virtual ICollection<PasswordResetToken>? PasswordResetTokens { get; set; }
    public virtual ICollection<EmailVerificationToken>? EmailVerificationTokens { get; set; }


}