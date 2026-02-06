using BookManageApp.Application.Commons;
using BookManageApp.Application.DTOs.User;

namespace BookManageApp.Application.Interfaces;

public interface IUserService
{
    Task<Result<UserProfileDto>> GetProfileAsync(Guid userId);
    Task<Result<PaginatedList<UserDto>>> GetUsersAsync(UserFilterDto filter);
    Task<Result<UserDto>> GetUserByIdAsync(Guid userId);
}
