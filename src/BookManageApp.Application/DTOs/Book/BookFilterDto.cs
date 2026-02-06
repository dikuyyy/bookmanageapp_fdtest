using System.ComponentModel.DataAnnotations;

namespace BookManageApp.Application.DTOs.Book;


public class BookFilterDto
{
    public string? Author { get; set; }
    public DateTime? DateFrom { get; set; }
    public DateTime? DateTo { get; set; }
    public int? Rating { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}