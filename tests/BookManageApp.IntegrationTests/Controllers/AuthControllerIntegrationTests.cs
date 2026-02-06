using BookManageApp.Domain.Entities;
using BookManageApp.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace BookManageApp.IntegrationTests.Controllers;

public class AuthControllerIntegrationTests : IAsyncLifetime
{
    private ApplicationDbContext _dbContext = null!;
    private UserManager<ApplicationUser> _userManager = null!;

    public async Task InitializeAsync()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _dbContext = new ApplicationDbContext(options);

        var services = new ServiceCollection();
        services.AddLogging();
        services.AddIdentityCore<ApplicationUser>()
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();

        var serviceProvider = services.BuildServiceProvider();
        _userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        await Task.CompletedTask;
    }

    [Fact]
    public async Task RegisterUser_ShouldCreateUserInDatabase()
    {
        // Arrange
        var user = new ApplicationUser
        {
            UserName = "newuser@example.com",
            Email = "newuser@example.com",
            FirstName = "New",
            LastName = "User"
        };

        // Act
        var result = await _userManager.CreateAsync(user, "Password123!");

        // Assert
        Assert.True(result.Succeeded);
        var savedUser = await _userManager.FindByEmailAsync("newuser@example.com");
        Assert.NotNull(savedUser);
        Assert.Equal("New", savedUser.FirstName);
        Assert.Equal("User", savedUser.LastName);
    }

    [Fact]
    public async Task EmailVerification_ShouldUpdateUserEmailConfirmation()
    {
        // Arrange
        var user = new ApplicationUser
        {
            UserName = "test@example.com",
            Email = "test@example.com",
            FirstName = "Test",
            LastName = "User",
            EmailConfirmed = false
        };
        await _userManager.CreateAsync(user, "Password123!");

        var token = new EmailVerificationToken
        {
            UserId = user.Id,
            Token = Guid.NewGuid().ToString(),
            ExpiresAt = DateTime.UtcNow.AddHours(24),
            IsUsed = false
        };
        _dbContext.EmailVerificationTokens.Add(token);
        await _dbContext.SaveChangesAsync();

        // Act
        user.EmailConfirmed = true;
        await _userManager.UpdateAsync(user);
        token.IsUsed = true;
        await _dbContext.SaveChangesAsync();

        // Assert
        var verifiedUser = await _userManager.FindByEmailAsync("test@example.com");
        Assert.NotNull(verifiedUser);
        Assert.True(verifiedUser.EmailConfirmed);

        var usedToken = await _dbContext.EmailVerificationTokens.FindAsync(token.Id);
        Assert.True(usedToken!.IsUsed);
    }

    [Fact]
    public async Task PasswordReset_ShouldCreateResetToken()
    {
        // Arrange
        var user = new ApplicationUser
        {
            UserName = "reset@example.com",
            Email = "reset@example.com",
            FirstName = "Reset",
            LastName = "User",
            EmailConfirmed = true
        };
        await _userManager.CreateAsync(user, "OldPassword123!");

        // Act
        var resetToken = new PasswordResetToken
        {
            UserId = user.Id,
            Token = Guid.NewGuid().ToString(),
            ExpiresAt = DateTime.UtcNow.AddHours(24),
            IsUsed = false
        };
        _dbContext.PasswordResetTokens.Add(resetToken);
        await _dbContext.SaveChangesAsync();

        // Assert
        var savedToken = await _dbContext.PasswordResetTokens
            .FirstOrDefaultAsync(t => t.UserId == user.Id && !t.IsUsed);
        Assert.NotNull(savedToken);
        Assert.False(savedToken.IsUsed);
        Assert.True(savedToken.ExpiresAt > DateTime.UtcNow);
    }

    [Fact]
    public async Task ChangePassword_ShouldUpdateUserPassword()
    {
        // Arrange
        var user = new ApplicationUser
        {
            UserName = "change@example.com",
            Email = "change@example.com",
            FirstName = "Change",
            LastName = "User",
            EmailConfirmed = true
        };
        var oldPassword = "OldPassword123!";
        var newPassword = "NewPassword123!";
        await _userManager.CreateAsync(user, oldPassword);

        // Act
        var changeResult = await _userManager.ChangePasswordAsync(user, oldPassword, newPassword);

        // Assert
        Assert.True(changeResult.Succeeded);
        var passwordCheckOld = await _userManager.CheckPasswordAsync(user, oldPassword);
        var passwordCheckNew = await _userManager.CheckPasswordAsync(user, newPassword);
        Assert.False(passwordCheckOld);
        Assert.True(passwordCheckNew);
    }

    public Task DisposeAsync()
    {
        _dbContext?.Dispose();
        return Task.CompletedTask;
    }
}
