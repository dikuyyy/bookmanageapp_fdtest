namespace BookManageApp.Application.DTOs.User;

public class UserFilterDto
{
    public string? SearchTerm { get; set; }
    public bool? EmailVerified { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}