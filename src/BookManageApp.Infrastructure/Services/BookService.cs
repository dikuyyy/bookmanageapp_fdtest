using BookManageApp.Application.Commons;
using BookManageApp.Application.DTOs.Book;
using BookManageApp.Application.Interfaces;
using BookManageApp.Domain.Entities;
using BookManageApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BookManageApp.Infrastructure.Services;

public class BookService : IBookService
{
    private readonly ApplicationDbContext _context;

    public BookService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<BookDto>> GetByIdAsync(Guid id)
    {
        var book = await _context.Books
            .Include(b => b.CreatedByUser)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (book == null)
        {
            return Result<BookDto>.Failure("Book not found.");
        }

        return Result<BookDto>.Success(MapToDto(book));
    }

    public async Task<Result<List<BookDto>>> GetUserBookAsync(Guid userId)
    {
        var books = await _context.Books
            .Where(b => b.CreatedByUserId == userId)
            .Include(b => b.CreatedByUser)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();

        return Result<List<BookDto>>.Success([.. books.Select(MapToDto)]);
    }

    public async Task<Result<PaginatedList<BookDto>>> GetAllBooksAsync(BookFilterDto filter)
    {
        var query = _context.Books
            .Include(b => b.CreatedByUser)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Author))
        {
            query = query.Where(b => b.Author.Contains(filter.Author));
        }

        if (filter.DateFrom.HasValue)
        {
            query = query.Where(b => b.CreatedAt >= filter.DateFrom.Value);
        }

        if (filter.DateTo.HasValue)
        {
            query = query.Where(b => b.CreatedAt <= filter.DateTo.Value);
        }

        if (filter.Rating.HasValue)
        {
            query = query.Where(b => b.Rating >= filter.Rating.Value);
        }

        query = query.OrderByDescending(b => b.CreatedAt);

        var totalCount = await query.CountAsync();
        var items = await query
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();

        var dtos = items.Select(MapToDto).ToList();
        var paginatedList = new PaginatedList<BookDto>(dtos, totalCount, filter.PageNumber, filter.PageSize);

        return Result<PaginatedList<BookDto>>.Success(paginatedList);
    }

    public async Task<Result<BookDto>> CreateAsync(Guid userId, CreateBookDto dto, string? thumbnailPath)
    {
        var book = new Book
        {
            Title = dto.Title,
            Author = dto.Author,
            Description = dto.Description,
            ThumbnailUrl = thumbnailPath,
            Rating = dto.Rating,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            CreatedByUserId = userId
        };

        _context.Books.Add(book);
        await _context.SaveChangesAsync();

        return Result<BookDto>.Success(MapToDto(book));
    }

    public async Task<Result<BookDto>> UpdateAsync(Guid userId, UpdateBookDto dto, string? thumbnailPath)
    {
        var book = await _context.Books
            .Include(b => b.CreatedByUser)
            .FirstOrDefaultAsync(b => b.Id == dto.Id);

        if (book == null)
        {
            return Result<BookDto>.Failure("Book not found.");
        }

        if (book.CreatedByUserId != userId)
        {
            return Result<BookDto>.Failure("You can only update your own books.");
        }

        book.Title = dto.Title;
        book.Author = dto.Author;
        book.Description = dto.Description;
        book.Rating = dto.Rating;
        book.UpdatedAt = DateTime.UtcNow;

        if (thumbnailPath != null)
        {
            book.ThumbnailUrl = thumbnailPath;
        }

        await _context.SaveChangesAsync();

        return Result<BookDto>.Success(MapToDto(book));
    }

    public async Task<Result> DeleteAsync(Guid userId, Guid bookId)
    {
        var book = await _context.Books.FindAsync(bookId);
        if (book == null)
        {
            return Result.Failure("Book not found.");
        }

        _context.Books.Remove(book);
        await _context.SaveChangesAsync();

        return Result.Success();
    }

    public async Task<List<string>> GetAuthorsAsync()
    {
        return await _context.Books
            .Select(b => b.Author)
            .Distinct()
            .ToListAsync();
    }

    private static BookDto MapToDto(Book book)
    {
        return new BookDto
        {
            Id = book.Id,
            Title = book.Title,
            Author = book.Author,
            Description = book.Description,
            ThumbnailUrl = book.ThumbnailUrl,
            Rating = book.Rating,
            CreatedAt = book.CreatedAt,
            UpdatedAt = book.UpdatedAt,
            CreatedByUserId = book.CreatedByUserId,
            CreatedByUserName = book.CreatedByUser?.FullName ?? "Unknown"
        };
    }
}
