using BookReviews.Web.Models;
using BookReviews.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BookReviews.Web.Controllers;

[Authorize]
public class ReviewsController : Controller
{
    private readonly IReviewService _reviews;
    private readonly IBookService _books;
    private readonly UserManager<IdentityUser> _userManager;

    public ReviewsController(IReviewService reviews, IBookService books, UserManager<IdentityUser> userManager)
    {
        _reviews = reviews;
        _books = books;
        _userManager = userManager;
    }

    // The id of the logged-in user
    private string CurrentUserId => _userManager.GetUserId(User)!;

    // GET: Reviews/Create?bookId=5
    public async Task<IActionResult> Create(int bookId)
    {
        var book = await _books.GetByIdAsync(bookId);
        if (book == null)
        {
            return NotFound();
        }
        return View(new ReviewFormViewModel { BookId = book.Id, BookTitle = book.Title });
    }

    // POST: Reviews/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ReviewFormViewModel input)
    {
        if (!ModelState.IsValid)
        {
            return View(input);
        }

        var review = new Review
        {
            BookId = input.BookId,
            UserId = CurrentUserId,
            Content = input.Content,
            Rating = input.Rating
        };
        var result = await _reviews.CreateAsync(review);

        if (result == ServiceResult.NotFound)
        {
            return NotFound();
        }
        if (result == ServiceResult.Conflict)
        {
            ModelState.AddModelError(string.Empty, "You have already reviewed this book.");
            return View(input);
        }
        return RedirectToAction("Details", "Books", new { id = input.BookId });
    }

    // GET: Reviews/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var review = await _reviews.GetByIdAsync(id);
        if (review == null)
        {
            return NotFound();
        }
        if (review.UserId != CurrentUserId)
        {
            return Forbid();
        }
        return View(new ReviewFormViewModel
        {
            BookId = review.BookId,
            BookTitle = review.Book.Title,
            Rating = review.Rating,
            Content = review.Content
        });
    }

    // POST: Reviews/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ReviewFormViewModel input)
    {
        if (!ModelState.IsValid)
        {
            return View(input);
        }

        var result = await _reviews.UpdateAsync(id, CurrentUserId, new Review { Content = input.Content, Rating = input.Rating });

        if (result == ServiceResult.NotFound)
        {
            return NotFound();
        }
        if (result == ServiceResult.Forbidden)
        {
            return Forbid();
        }
        return RedirectToAction("Details", "Books", new { id = input.BookId });
    }

    // POST: Reviews/Delete/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, int bookId)
    {
        var result = await _reviews.DeleteAsync(id, CurrentUserId);

        if (result == ServiceResult.NotFound)
        {
            return NotFound();
        }
        if (result == ServiceResult.Forbidden)
        {
            return Forbid();
        }
        return RedirectToAction("Details", "Books", new { id = bookId });
    }
}