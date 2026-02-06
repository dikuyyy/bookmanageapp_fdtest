namespace BookManageApp.Application.Interfaces;

public interface IEmailService
{
    Task SendEmailVerificationAsync(string email, string firstName, string verificationLink);
    Task SendPasswordResetAsync(string email, string firstName, string resetLink);
}
