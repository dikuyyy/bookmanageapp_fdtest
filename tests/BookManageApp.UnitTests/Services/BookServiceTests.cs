using BookManageApp.Application.DTOs.Book;
using BookManageApp.Domain.Entities;
using BookManageApp.Infrastructure.Data;
using BookManageApp.Infrastructure.Services;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace BookManageApp.UnitTests.Services;

public class BookServiceTests
{
    private readonly ApplicationDbContext _dbContext;
    private readonly BookService _bookService;
    private readonly Guid _userId;

    public BookServiceTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        _dbContext = new ApplicationDbContext(options);
        _bookService = new BookService(_dbContext);
        _userId = Guid.NewGuid();
    }

    [Fact]
    public async Task GetByIdAsync_WithValidId_ShouldReturnBook()
    {
        // Arrange
        var book = new Book
        {
            Id = Guid.NewGuid(),
            Title = "Test Book",
            Author = "Test Author",
            Rating = 5,
            CreatedByUserId = _userId
        };
        _dbContext.Books.Add(book);
        await _dbContext.SaveChangesAsync();

        // Act
        var result = await _bookService.GetByIdAsync(book.Id);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.Title.Should().Be("Test Book");
        result.Data.Author.Should().Be("Test Author");
    }

    [Fact]
    public async Task GetByIdAsync_WithInvalidId_ShouldReturnFailure()
    {
        // Act
        var result = await _bookService.GetByIdAsync(Guid.NewGuid());

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorMessage.Should().Contain("not found");
    }

    [Fact]
    public async Task CreateAsync_WithValidData_ShouldSucceed()
    {
        // Arrange
        var createDto = new CreateBookDto
        {
            Title = "New Book",
            Author = "New Author",
            Description = "Test Description",
            Rating = 4
        };

        // Act
        var result = await _bookService.CreateAsync(_userId, createDto, null);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.Title.Should().Be("New Book");

        var bookInDb = await _dbContext.Books.FindAsync(result.Data.Id);
        bookInDb.Should().NotBeNull();
        bookInDb!.Title.Should().Be("New Book");
    }

    [Fact]
    public async Task UpdateAsync_WithValidData_ShouldSucceed()
    {
        // Arrange
        var book = new Book
        {
            Id = Guid.NewGuid(),
            Title = "Original Title",
            Author = "Original Author",
            Rating = 3,
            CreatedByUserId = _userId
        };
        _dbContext.Books.Add(book);
        await _dbContext.SaveChangesAsync();

        var updateDto = new UpdateBookDto
        {
            Id = book.Id,
            Title = "Updated Title",
            Author = "Updated Author",
            Rating = 5
        };

        // Act
        var result = await _bookService.UpdateAsync(_userId, updateDto, null);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data!.Title.Should().Be("Updated Title");
        result.Data.Author.Should().Be("Updated Author");
        result.Data.Rating.Should().Be(5);
    }

    [Fact]
    public async Task UpdateAsync_WithUnauthorizedUser_ShouldFail()
    {
        // Arrange
        var book = new Book
        {
            Id = Guid.NewGuid(),
            Title = "Original Title",
            Author = "Original Author",
            Rating = 3,
            CreatedByUserId = _userId
        };
        _dbContext.Books.Add(book);
        await _dbContext.SaveChangesAsync();

        var updateDto = new UpdateBookDto
        {
            Id = book.Id,
            Title = "Updated Title",
            Author = "Updated Author",
            Rating = 5
        };

        var differentUserId = Guid.NewGuid();

        // Act
        var result = await _bookService.UpdateAsync(differentUserId, updateDto, null);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorMessage.Should().Contain("your own books");
    }

    [Fact]
    public async Task DeleteAsync_WithValidId_ShouldSucceed()
    {
        // Arrange
        var book = new Book
        {
            Id = Guid.NewGuid(),
            Title = "Test Book",
            Author = "Test Author",
            Rating = 4,
            CreatedByUserId = _userId
        };
        _dbContext.Books.Add(book);
        await _dbContext.SaveChangesAsync();

        // Act
        var result = await _bookService.DeleteAsync(_userId, book.Id);

        // Assert
        result.IsSuccess.Should().BeTrue();
        var deletedBook = await _dbContext.Books.FindAsync(book.Id);
        deletedBook.Should().BeNull();
    }

    [Fact]
    public async Task GetAllBooksAsync_WithFilter_ShouldReturnFilteredBooks()
    {
        // Arrange
        _dbContext.Books.AddRange(new List<Book>
        {
            new Book { Title = "Book 1", Author = "Author A", Rating = 5, CreatedByUserId = _userId },
            new Book { Title = "Book 2", Author = "Author B", Rating = 3, CreatedByUserId = _userId },
            new Book { Title = "Book 3", Author = "Author A", Rating = 4, CreatedByUserId = _userId }
        });
        await _dbContext.SaveChangesAsync();

        var filter = new BookFilterDto
        {
            Author = "Author A",
            PageNumber = 1,
            PageSize = 10
        };

        // Act
        var result = await _bookService.GetAllBooksAsync(filter);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.Items.Should().HaveCount(2);
        result.Data.Items.Should().AllSatisfy(b => b.Author.Should().Be("Author A"));
    }

    [Fact]
    public async Task GetUserBookAsync_ShouldReturnOnlyUserBooks()
    {
        // Arrange
        var otherUserId = Guid.NewGuid();
        _dbContext.Books.AddRange(new List<Book>
        {
            new Book { Title = "User Book 1", Author = "Author A", Rating = 5, CreatedByUserId = _userId },
            new Book { Title = "User Book 2", Author = "Author B", Rating = 3, CreatedByUserId = _userId },
            new Book { Title = "Other User Book", Author = "Author C", Rating = 4, CreatedByUserId = otherUserId }
        });
        await _dbContext.SaveChangesAsync();

        // Act
        var result = await _bookService.GetUserBookAsync(_userId);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().HaveCount(2);
        result.Data.Should().AllSatisfy(b => b.CreatedByUserId.Should().Be(_userId));
    }
}
