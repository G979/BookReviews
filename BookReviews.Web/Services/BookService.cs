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

    public async Task<List<Book>> GetAllAsync()
    {
        return await _context.Books
            .AsNoTracking()
            .OrderBy(b => b.Title)
            .ToListAsync();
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