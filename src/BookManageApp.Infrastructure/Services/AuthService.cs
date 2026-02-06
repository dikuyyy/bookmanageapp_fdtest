using BookManageApp.Application.Commons;
using BookManageApp.Application.DTOs.Auth;
using BookManageApp.Application.Interfaces;
using BookManageApp.Domain.Entities;
using BookManageApp.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using BookManageApp.Application.DTOs.Book;

namespace BookManageApp.Infrastructure.Services;

public class AuthService(
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager,
    ApplicationDbContext context,
    IEmailService emailService,
    IHttpContextAccessor httpContextAccessor) : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager = userManager;
    private readonly SignInManager<ApplicationUser> _signInManager = signInManager;
    private readonly ApplicationDbContext _context = context;
    private readonly IEmailService _emailService = emailService;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

    public async Task<Result> RegisterAsync(RegisterDto dto)
    {
        var existingUser = await _userManager.FindByEmailAsync(dto.Email);
        if (existingUser != null)
        {
            return Result.Failure("A user with this email already exist.");
        }

        var user = new ApplicationUser
        {
            UserName = dto.Email,
            Email = dto.Email,
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            EmailConfirmed = false
        };

        var result = await _userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
        {
            return Result.Failure([.. result.Errors.Select(e => e.Description)]);
        }

        await SendVerificationEmailAsync(user);

        return Result.Success();
    }

    public async Task<Result> LoginAsync(LoginDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user == null)
        {
            return Result.Failure("Invalid email or password.");
        }

        if (!user.EmailConfirmed)
        {
            return Result.Failure("Email is not verified. Please verify your email before logging in.");
        }

        var result = await _signInManager.PasswordSignInAsync(user, dto.Password, isPersistent: false, lockoutOnFailure: false);
        if (!result.Succeeded)
        {
            return Result.Failure("Invalid email or password.");
        }

        return Result.Success();
    }

    public async Task<Result> LogoutAsync()
    {
        await _signInManager.SignOutAsync();
        return Result.Success();
    }

    public async Task<Result> ForgotPasswordAsync(ForgotPasswordDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user == null)
        {
            return Result.Success();
        }

        var existingTokens = await _context.PasswordResetTokens
            .Where(t => t.UserId == user.Id && !t.IsUsed && t.ExpiresAt > DateTime.UtcNow)
            .ToListAsync();

        foreach (var token in existingTokens)
        {
            token.IsUsed = true;
        }

        var resetToken = new PasswordResetToken
        {
            UserId = user.Id,
            Token = Guid.NewGuid().ToString("N") + Guid.NewGuid().ToString("N"),
            ExpiresAt = DateTime.UtcNow.AddHours(24)
        };

        _context.PasswordResetTokens.Add(resetToken);
        await _context.SaveChangesAsync();

        var request = _httpContextAccessor.HttpContext?.Request;
        var resetLink = $"{request?.Scheme}://{request?.Host}/Auth/ResetPassword?token={resetToken.Token}&email={Uri.EscapeDataString(user.Email!)}";

        await _emailService.SendPasswordResetAsync(user.Email!, user.FirstName, resetLink);

        return Result.Success();
    }

    public async Task<Result> ResetPasswordAsync(ResetPasswordDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user == null)
        {
            return Result.Failure("Invalid email or token.");
        }

        var tokenRecord = await _context.PasswordResetTokens
            .FirstOrDefaultAsync(t => t.Token == dto.Token && t.UserId == user.Id);

        if (tokenRecord == null || !tokenRecord.IsValid)
        {
            return Result.Failure("Invalid or expired token.");
        }

        var resetToken = await _userManager.GeneratePasswordResetTokenAsync(user);
        var result = await _userManager.ResetPasswordAsync(user, resetToken, dto.NewPassword);

        if (!result.Succeeded)
        {
            return Result.Failure([.. result.Errors.Select(e => e.Description)]);
        }

        tokenRecord!.IsUsed = true;
        await _context.SaveChangesAsync();
        return Result.Success();
    }

    public async Task<Result> ChangePasswordAsync(Guid userId, ChangePasswordDto dto)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null)
        {
            return Result.Failure("User not found.");
        }

        var result = await _userManager.ChangePasswordAsync(user, dto.CurrentPassword, dto.NewPassword);
        if (!result.Succeeded)
        {
            return Result.Failure([.. result.Errors.Select(e => e.Description)]);
        }

        return Result.Success();
    }

    public async Task<Result> VerifyEmailAsync(VerifyEmailDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user == null)
        {
            return Result.Failure("Invalid email or token.");
        }

        var tokenRecord = await _context.EmailVerificationTokens
            .FirstOrDefaultAsync(t => t.Token == dto.Token && t.UserId == user.Id);

        if (tokenRecord == null || !tokenRecord.IsValid)
        {
            return Result.Failure("Invalid or expired token.");
        }

        user.EmailConfirmed = true;
        user.UpdatedAt = DateTime.UtcNow;
        await _userManager.UpdateAsync(user);

        tokenRecord!.IsUsed = true;
        await _context.SaveChangesAsync();

        return Result.Success();
    }

    public async Task<Result> ResendVerificationEmailAsync(string email)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
        {
            return Result.Failure("User not found.");
        }

        if (user.EmailConfirmed)
        {
            return Result.Failure("Email is already verified.");
        }

        await SendVerificationEmailAsync(user);
        return Result.Success();
    }

    public async Task SendVerificationEmailAsync(ApplicationUser user)
    {
        var existingTokens = await _context.EmailVerificationTokens
            .Where(t => t.UserId == user.Id && t.ExpiresAt > DateTime.UtcNow)
            .ToListAsync();

        foreach (var token in existingTokens)
        {
            token.IsUsed = true;
        }

        var verificationToken = new EmailVerificationToken
        {
            UserId = user.Id,
            Token = Guid.NewGuid().ToString("N") + Guid.NewGuid().ToString("N"),
            ExpiresAt = DateTime.UtcNow.AddHours(24),
        };

        _context.EmailVerificationTokens.Add(verificationToken);
        await _context.SaveChangesAsync();

        var request = _httpContextAccessor.HttpContext?.Request;
        var verificationLink = $"{request?.Scheme}://{request?.Host}/Auth/VerifyEmail?token={verificationToken.Token}&email={Uri.EscapeDataString(user.Email!)}";

        await _emailService.SendEmailVerificationAsync(user.Email!, user.FirstName, verificationLink);
    }
}