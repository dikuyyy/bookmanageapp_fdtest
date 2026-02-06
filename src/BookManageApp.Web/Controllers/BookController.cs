using System.Security.Claims;
using BookManageApp.Application.DTOs.Book;
using BookManageApp.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookManageApp.Web.Controllers;

[Authorize]
public class BooksController : Controller
{
    private readonly IBookService _bookService;
    private readonly IFileStorageService _fileStorageService;

    public BooksController(IBookService bookService, IFileStorageService fileStorageService)
    {
        _bookService = bookService;
        _fileStorageService = fileStorageService;
    }

    public async Task<IActionResult> Index()
    {
        var userId = GetCurrentUserId();
        var result = await _bookService.GetUserBookAsync(userId);

        return View(result.Data);
    }

    public async Task<IActionResult> Details(Guid id)
    {
        var result = await _bookService.GetByIdAsync(id);

        if (!result.IsSuccess)
        {
            TempData["ErrorMessage"] = "Book not found.";
            return RedirectToAction(nameof(Index));
        }

        return View(result.Data);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateBookDto model, IFormFile? thumbnail)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        string? thumbnailPath = null;
        if (thumbnail != null && thumbnail.Length > 0)
        {
            // Validate file type
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
            var extension = Path.GetExtension(thumbnail.FileName).ToLowerInvariant();

            if (!allowedExtensions.Contains(extension))
            {
                ModelState.AddModelError("thumbnail", "Only image files (jpg, jpeg, png, gif, webp) are allowed.");
                return View(model);
            }

            // Validate file size (max 5MB)
            if (thumbnail.Length > 5 * 1024 * 1024)
            {
                ModelState.AddModelError("thumbnail", "File size cannot exceed 5MB.");
                return View(model);
            }

            using var stream = thumbnail.OpenReadStream();
            thumbnailPath = await _fileStorageService.SaveFileAsync(stream, thumbnail.FileName, "books");
        }

        var userId = GetCurrentUserId();
        var result = await _bookService.CreateAsync(userId, model, thumbnailPath);

        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Failed to create book.");
            return View(model);
        }

        TempData["SuccessMessage"] = "Book created successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(Guid id)
    {
        var result = await _bookService.GetByIdAsync(id);

        if (!result.IsSuccess)
        {
            TempData["ErrorMessage"] = "Book not found.";
            return RedirectToAction(nameof(Index));
        }

        var userId = GetCurrentUserId();
        if (result.Data!.CreatedByUserId != userId)
        {
            TempData["ErrorMessage"] = "You can only edit your own books.";
            return RedirectToAction(nameof(Index));
        }

        if (!ModelState.IsValid)
        {
            return View();
        }

        var model = new UpdateBookDto
        {
            Id = result.Data.Id,
            Title = result.Data.Title,
            Author = result.Data.Author,
            Description = result.Data.Description,
            Rating = result.Data.Rating
        };

        ViewBag.CurrentThumbnail = result.Data.ThumbnailUrl;
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(UpdateBookDto model, IFormFile? thumbnail)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        string? thumbnailPath = null;
        if (thumbnail != null && thumbnail.Length > 0)
        {
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
            var extension = Path.GetExtension(thumbnail.FileName).ToLowerInvariant();

            if (!allowedExtensions.Contains(extension))
            {
                ModelState.AddModelError("thumbnail", "Only image files (jpg, jpeg, png, gif, webp) are allowed.");
                return View(model);
            }

            if (thumbnail.Length > 5 * 1024 * 1024)
            {
                ModelState.AddModelError("thumbnail", "File size cannot exceed 5MB.");
                return View(model);
            }

            using var stream = thumbnail.OpenReadStream();
            thumbnailPath = await _fileStorageService.SaveFileAsync(stream, thumbnail.FileName, "books");
        }

        var userId = GetCurrentUserId();
        var result = await _bookService.UpdateAsync(userId, model, thumbnailPath);

        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Failed to update book.");
            return View(model);
        }

        TempData["SuccessMessage"] = "Book updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _bookService.GetByIdAsync(id);

        if (!result.IsSuccess)
        {
            TempData["ErrorMessage"] = "Book not found.";
            return RedirectToAction(nameof(Index));
        }

        var userId = GetCurrentUserId();
        if (result.Data!.CreatedByUserId != userId)
        {
            TempData["ErrorMessage"] = "You can only delete your own books.";
            return RedirectToAction(nameof(Index));
        }

        return View(result.Data);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(Guid id)
    {
        var userId = GetCurrentUserId();

        // Get book to delete thumbnail
        var bookResult = await _bookService.GetByIdAsync(id);
        if (bookResult.IsSuccess && !string.IsNullOrEmpty(bookResult.Data?.ThumbnailUrl))
        {
            await _fileStorageService.DeleteFileAsync(bookResult.Data.ThumbnailUrl);
        }

        var result = await _bookService.DeleteAsync(userId, id);

        if (!result.IsSuccess)
        {
            TempData["ErrorMessage"] = result.ErrorMessage ?? "Failed to delete book.";
            return RedirectToAction(nameof(Index));
        }

        TempData["SuccessMessage"] = "Book deleted successfully.";
        return RedirectToAction(nameof(Index));
    }

    private Guid GetCurrentUserId()
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.Parse(userIdClaim!);
    }
}
