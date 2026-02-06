using BookManageApp.Application.DTOs.Book;
using BookManageApp.Domain.Entities;
using BookManageApp.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace BookManageApp.IntegrationTests.Controllers;

public class BooksControllerIntegrationTests : IAsyncLifetime
{
    private ApplicationDbContext _dbContext = null!;
    private UserManager<ApplicationUser> _userManager = null!;
    private ApplicationUser _testUser = null!;

    public async Task InitializeAsync()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _dbContext = new ApplicationDbContext(options);

        var services = new ServiceCollection();
        services.AddLogging();
        services.AddIdentityCore<ApplicationUser>()
            .AddEntityFrameworkStores<ApplicationDbContext>();

        var serviceProvider = services.BuildServiceProvider();
        _userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        _testUser = new ApplicationUser
        {
            UserName = "test@example.com",
            Email = "test@example.com",
            FirstName = "Test",
            LastName = "User",
            EmailConfirmed = true
        };

        await _userManager.CreateAsync(_testUser, "Password123!");
    }

    [Fact]
    public async Task CreateBook_ShouldAddBookToDatabase()
    {
        var book = new Book
        {
            Title = "Test Book",
            Author = "Test Author",
            Description = "Test Description",
            Rating = 5,
            CreatedByUserId = _testUser.Id
        };

        _dbContext.Books.Add(book);
        await _dbContext.SaveChangesAsync();

        // Assert
        var savedBook = await _dbContext.Books.FindAsync(book.Id);
        Assert.NotNull(savedBook);
        Assert.Equal("Test Book", savedBook.Title);
        Assert.Equal("Test Author", savedBook.Author);
    }

    [Fact]
    public async Task GetUserBooks_ShouldReturnOnlyUserBooks()
    {
        // Arrange
        var book1 = new Book
        {
            Title = "User Book 1",
            Author = "Author 1",
            Rating = 4,
            CreatedByUserId = _testUser.Id
        };
        var book2 = new Book
        {
            Title = "User Book 2",
            Author = "Author 2",
            Rating = 5,
            CreatedByUserId = _testUser.Id
        };
        var otherUserBook = new Book
        {
            Title = "Other Book",
            Author = "Author 3",
            Rating = 3,
            CreatedByUserId = Guid.NewGuid()
        };

        _dbContext.Books.AddRange(book1, book2, otherUserBook);
        await _dbContext.SaveChangesAsync();

        // Act
        var userBooks = await _dbContext.Books
            .Where(b => b.CreatedByUserId == _testUser.Id)
            .ToListAsync();

        // Assert
        Assert.Equal(2, userBooks.Count);
        Assert.All(userBooks, b => Assert.Equal(_testUser.Id, b.CreatedByUserId));
    }

    [Fact]
    public async Task UpdateBook_ShouldModifyBookData()
    {
        // Arrange
        var book = new Book
        {
            Title = "Original Title",
            Author = "Original Author",
            Rating = 3,
            CreatedByUserId = _testUser.Id
        };
        _dbContext.Books.Add(book);
        await _dbContext.SaveChangesAsync();

        // Act
        book.Title = "Updated Title";
        book.Author = "Updated Author";
        book.Rating = 5;
        await _dbContext.SaveChangesAsync();

        // Assert
        var updatedBook = await _dbContext.Books.FindAsync(book.Id);
        Assert.NotNull(updatedBook);
        Assert.Equal("Updated Title", updatedBook.Title);
        Assert.Equal("Updated Author", updatedBook.Author);
        Assert.Equal(5, updatedBook.Rating);
    }

    [Fact]
    public async Task DeleteBook_ShouldRemoveBookFromDatabase()
    {
        // Arrange
        var book = new Book
        {
            Title = "Book to Delete",
            Author = "Author",
            Rating = 4,
            CreatedByUserId = _testUser.Id
        };
        _dbContext.Books.Add(book);
        await _dbContext.SaveChangesAsync();

        // Act
        _dbContext.Books.Remove(book);
        await _dbContext.SaveChangesAsync();

        // Assert
        var deletedBook = await _dbContext.Books.FindAsync(book.Id);
        Assert.Null(deletedBook);
    }

    public Task DisposeAsync()
    {
        _dbContext?.Dispose();
        return Task.CompletedTask;
    }
}
