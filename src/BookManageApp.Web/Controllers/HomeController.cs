using System.Diagnostics;
using System.Security.Claims;
using BookManageApp.Application.DTOs.Auth;
using BookManageApp.Application.Interfaces;
using BookManageApp.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookManageApp.Web.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly IUserService _userService;
    private readonly IAuthService _authService;

    public HomeController(
        ILogger<HomeController> logger,
        IUserService userService,
        IAuthService authService)
    {
        _logger = logger;
        _userService = userService;
        _authService = authService;
    }

    public async Task<IActionResult> Index()
    {
        var userId = GetCurrentUserId();
        var result = await _userService.GetProfileAsync(userId);

        if (!result.IsSuccess)
        {
            return RedirectToAction("Login", "Auth");
        }

        return View(result.Data);
    }

    [HttpGet]
    public async Task<IActionResult> Profile()
    {
        var userId = GetCurrentUserId();
        var result = await _userService.GetProfileAsync(userId);

        if (!result.IsSuccess)
        {
            return RedirectToAction("Login", "Auth");
        }

        return View(result.Data);
    }

    [HttpGet]
    public IActionResult ChangePassword()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(ChangePasswordDto model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var userId = GetCurrentUserId();
        var result = await _authService.ChangePasswordAsync(userId, model);

        if (!result.IsSuccess)
        {
            foreach (var error in result.Errors.Any() ? result.Errors : new List<string> { result.ErrorMessage ?? "Password change failed." })
            {
                ModelState.AddModelError(string.Empty, error);
            }
            return View(model);
        }

        TempData["SuccessMessage"] = "Your password has been changed successfully.";
        return RedirectToAction(nameof(Profile));
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    private Guid GetCurrentUserId()
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.Parse(userIdClaim!);
    }
}
