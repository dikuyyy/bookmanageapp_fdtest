using BookManageApp.Application.DTOs.Book;
using BookManageApp.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BookManageApp.Web.Controllers;

public class LandingController : Controller
{
    private readonly IBookService _bookService;

    public LandingController(IBookService bookService)
    {
        _bookService = bookService;
    }

    public async Task<IActionResult> Index(BookFilterDto filter)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Home");
        }

        filter.PageSize = 12;
        var result = await _bookService.GetAllBooksAsync(filter);

        var authors = await _bookService.GetAuthorsAsync();
        ViewBag.Authors = authors;
        ViewBag.Filter = filter;

        return View(result.Data);
    }
}
