using BookManageApp.Domain.Common;

namespace BookManageApp.Domain.Entities;

public class EmailVerificationToken : BaseEntity
{
    public Guid UserId { get; set; }
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public bool IsUsed { get; set; } = false;
    public virtual ApplicationUser? User { get; set; }
    public bool IsValid => !IsUsed && DateTime.UtcNow < ExpiresAt;

}