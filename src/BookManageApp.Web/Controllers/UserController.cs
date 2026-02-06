using System.Security.Claims;
using BookManageApp.Application.DTOs.User;
using BookManageApp.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookManageApp.Web.Controllers;

[Authorize]
public class UsersController : Controller
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    public async Task<IActionResult> Index(UserFilterDto filter)
    {
        filter.PageSize = 10;
        var result = await _userService.GetUsersAsync(filter);

        ViewBag.Filter = filter;
        return View(result.Data);
    }

    public async Task<IActionResult> Details(Guid id)
    {
        var result = await _userService.GetUserByIdAsync(id);

        if (!result.IsSuccess)
        {
            TempData["ErrorMessage"] = "User not found.";
            return RedirectToAction(nameof(Index));
        }

        return View(result.Data);
    }
}
