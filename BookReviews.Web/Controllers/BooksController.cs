using Microsoft.AspNetCore.Mvc;
using BookReviews.Web.Data;
using BookReviews.Web.Models;
using BookReviews.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Identity;

namespace BookReviews.Web.Controllers
{
    public class BooksController : Controller
    {
        private readonly IBookService _books;
        private readonly IReviewService _reviews;
        private readonly UserManager<IdentityUser> _userManager;
        private const int PageSize = 5;

        public BooksController(IBookService books, IReviewService reviews, UserManager<IdentityUser> userManager)
        {
            _books = books;
            _reviews = reviews;
            _userManager = userManager;
        }

        // GET: Books
        public async Task<IActionResult> Index(string? bookGenre, string? searchString, int? year,string? sortOrder, int? pageNumber)
        {
            var genres = await _books.GetGenresAsync();
            var books = await _books.SearchAsync(searchString, bookGenre, year,sortOrder, pageNumber?? 1, PageSize);

            var bookGenreVM = new BookGenreViewModel
            {
                Genres = new SelectList(genres),
                Books = books,
                BookGenre = bookGenre,
                SearchString = searchString,
                Year = year,
                SortOrder = sortOrder
            };
            return View(bookGenreVM);
        }

        // GET: Books/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var book = await _books.GetByIdAsync(id.Value);
            if (book == null)
            {
                return NotFound();
            }

                var viewModel = new BookDetailsViewModel
            {
                Book = book,
                Reviews = await _reviews.GetForBookAsync(book.Id),
                CurrentUserId = _userManager.GetUserId(User)
            };
            return View(viewModel);
        }

        // GET: Books/Create
        [Authorize(Roles = AppRoles.Admin)]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Books/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [Authorize(Roles = AppRoles.Admin)]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BookFormViewModel input)

        {
            if (ModelState.IsValid)
            {
                var book = new Book
                {
                    Title = input.Title,
                    Author = input.Author,
                    PublishedYear = input.PublishedYear,
                    Genre = input.Genre
                };
                await _books.CreateAsync(book);
                return RedirectToAction(nameof(Index));
            }
            return View(input);
        }

        // GET: Books/Edit/5
        [Authorize(Roles = AppRoles.Admin)]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var book = await _books.GetByIdAsync(id.Value);
            if (book == null)
            {
                return NotFound();
            }
            var input = new BookFormViewModel 
            { 
                Title = book.Title,
                Author = book.Author,
                PublishedYear = book.PublishedYear,
                Genre = book.Genre
            };
            return View(input);
        }

        // POST: Books/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [Authorize(Roles = AppRoles.Admin)]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, BookFormViewModel input)
        {
            if (ModelState.IsValid)
            {
                var book = new Book
                {
                    Title = input.Title,
                    Author = input.Author,
                    PublishedYear = input.PublishedYear,
                    Genre = input.Genre
                };
                if (!await _books.UpdateAsync(id, book)) return NotFound();
                return RedirectToAction(nameof(Index));
            }
            return View(input);
        }

        // GET: Books/Delete/5
        [Authorize(Roles = AppRoles.Admin)]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var book = await _books.GetByIdAsync(id.Value);
            if (book == null)
            {
                return NotFound();
            }

            return View(book);
        }

        // POST: Books/Delete/5
        [Authorize(Roles = AppRoles.Admin)]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (!await _books.DeleteAsync(id)) return NotFound();
            return RedirectToAction(nameof(Index));
        }
    }
}
