
using BookManageApp.Application.Commons;
using BookManageApp.Application.DTOs.Auth;
using BookManageApp.Application.DTOs.Book;

namespace BookManageApp.Application.Interfaces;

public interface IAuthService
{
    Task<Result> RegisterAsync(RegisterDto dto);
    Task<Result> LoginAsync(LoginDto dto);
    Task<Result> LogoutAsync();
    Task<Result> ForgotPasswordAsync(ForgotPasswordDto dto);
    Task<Result> ResetPasswordAsync(ResetPasswordDto dto);
    Task<Result> ChangePasswordAsync(Guid userId, ChangePasswordDto dto);
    Task<Result> VerifyEmailAsync(VerifyEmailDto dto);
    Task<Result> ResendVerificationEmailAsync(string email);
}