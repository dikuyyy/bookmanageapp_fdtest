using BookManageApp.Domain.Common;

namespace BookManageApp.Domain.Entities;

public class Book : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? ThumbnailUrl { get; set; }
    public int Rating { get; set; }
    public virtual ApplicationUser? CreatedByUser { get; set; }

    public Guid CreatedByUserId { get; set; }
}