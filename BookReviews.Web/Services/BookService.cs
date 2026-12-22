using BookReviews.Web.Models;
using BookReviews.Web.Data;
using Microsoft.EntityFrameworkCore;

namespace BookReviews.Web.Services;

public class BookService : IBookService
{
    private readonly ApplicationDbContext _context;
    public BookService(ApplicationDbContext context)
    {
        _context = context;
    }
    public async Task CreateAsync(Book book)
    {
        _context.Add(book);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var book = await _context.Books.FindAsync(id);
        if (book == null)
        {
            return false;
        }
        _context.Books.Remove(book);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<List<string>> GetGenresAsync()
    {
        var genreQuery = from m in _context.Books
                            select m.Genre;

        return await genreQuery.Distinct().OrderBy(g => g).ToListAsync();
    }

    public async Task<PaginatedList<Book>> SearchAsync(string? searchString, string? bookGenre, int? year, string? sortOrder, int pageNumber, int pageSize)
    {
        if(pageNumber < 1)
        {
            pageNumber = 1;
        }
        var books = from m in _context.Books
                        select m;

        if (!string.IsNullOrEmpty(searchString))
        {
            books = books.Where(s => s.Title.Contains(searchString));
        }

        if (!string.IsNullOrEmpty(bookGenre))
        {
            books = books.Where(x => x.Genre == bookGenre);
        }

        if (year.HasValue)
        {
            books = books.Where(x => x.PublishedYear == year);
        }

        switch (sortOrder)
        {
            case "title_desc":
                books = books.OrderByDescending(s => s.Title);
                break;
            case "year":
                books = books.OrderBy(s => s.PublishedYear).ThenBy(s => s.Title);
                break;
            case "year_desc":
                books = books.OrderByDescending(s => s.PublishedYear).ThenBy(s => s.Title);
                break;
            default:
                books = books.OrderBy(s => s.Title);
                break;
        }
        return await PaginatedList<Book>.CreateAsync(books.AsNoTracking(), pageNumber, pageSize);
    }

    public async Task<Book?> GetByIdAsync(int id)
    {
        return await _context.Books
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);
    }

    public async Task<bool> UpdateAsync(int id, Book input)
    {
        var book = await _context.Books.FindAsync(id);
        if (book == null)
        {
            return false;
        }
        book.Title = input.Title;
        book.Author = input.Author;
        book.PublishedYear = input.PublishedYear;
        book.Genre = input.Genre;
        await _context.SaveChangesAsync();
        return true;

    }
}