using BookManageApp.Application.Commons;
using BookManageApp.Application.DTOs.User;
using BookManageApp.Application.Interfaces;
using BookManageApp.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BookManageApp.Infrastructure.Services;


public class UserService : IUserService
{
    private readonly UserManager<ApplicationUser> _userManager;

    public UserService(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<Result<UserProfileDto>> GetProfileAsync(Guid userId)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null)
        {
            return Result<UserProfileDto>.Failure("User not found.");
        }

        return Result<UserProfileDto>.Success(new UserProfileDto
        {
            Id = user.Id,
            Email = user.Email!,
            FirstName = user.FirstName,
            LastName = user.LastName,
            FullName = user.FullName,
            EmailConfirmed = user.EmailConfirmed,
            CreatedAt = user.CreatedAt
        });
    }

    public async Task<Result<PaginatedList<UserDto>>> GetUsersAsync(UserFilterDto filter)
    {
        var query = _userManager.Users.AsQueryable();

        // Apply search filter
        if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
        {
            var searchTerm = filter.SearchTerm.ToLower();
            query = query.Where(u =>
                u.Email!.ToLower().Contains(searchTerm) ||
                u.FirstName.ToLower().Contains(searchTerm) ||
                u.LastName.ToLower().Contains(searchTerm));
        }

        // Apply email verification filter
        if (filter.EmailVerified.HasValue)
        {
            query = query.Where(u => u.EmailConfirmed == filter.EmailVerified.Value);
        }

        // Order by creation date
        query = query.OrderByDescending(u => u.CreatedAt);

        // Get total count
        var totalCount = await query.CountAsync();

        // Apply pagination
        var users = await query
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();

        var dtos = users.Select(u => new UserDto
        {
            Id = u.Id,
            Email = u.Email!,
            FirstName = u.FirstName,
            LastName = u.LastName,
            FullName = u.FullName,
            EmailConfirmed = u.EmailConfirmed,
            CreatedAt = u.CreatedAt
        }).ToList();

        var paginatedList = new PaginatedList<UserDto>(dtos, totalCount, filter.PageNumber, filter.PageSize);

        return Result<PaginatedList<UserDto>>.Success(paginatedList);
    }

    public async Task<Result<UserDto>> GetUserByIdAsync(Guid userId)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null)
        {
            return Result<UserDto>.Failure("User not found.");
        }

        return Result<UserDto>.Success(new UserDto
        {
            Id = user.Id,
            Email = user.Email!,
            FirstName = user.FirstName,
            LastName = user.LastName,
            FullName = user.FullName,
            EmailConfirmed = user.EmailConfirmed,
            CreatedAt = user.CreatedAt
        });
    }
}
