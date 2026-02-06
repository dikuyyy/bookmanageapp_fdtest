using BookManageApp.Application.Commons;
using BookManageApp.Application.DTOs.Book;
using BookManageApp.Domain.Entities;

namespace BookManageApp.Application.Interfaces;

public interface IBookService
{
    Task<Result<BookDto>> GetByIdAsync(Guid id);
    Task<Result<List<BookDto>>> GetUserBookAsync(Guid userId);
    Task<Result<PaginatedList<BookDto>>> GetAllBooksAsync(BookFilterDto filter);
    Task<Result<BookDto>> CreateAsync(Guid userId, CreateBookDto dto, string? thumbnailPath);
    Task<Result<BookDto>> UpdateAsync(Guid userId, UpdateBookDto dto, string? thumbnailPath);
    Task<Result> DeleteAsync(Guid userId, Guid bookId);
    Task<List<string>> GetAuthorsAsync();
}