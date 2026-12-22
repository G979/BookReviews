using BookReviews.Web.Models;

namespace BookReviews.Web.Services;

public interface IBookService
{
    Task<List<string>> GetGenresAsync();
    Task<List<Book>> SearchAsync(string? searchString, string? bookGenre, int? year);
    Task<Book?> GetByIdAsync(int id);
    Task CreateAsync(Book book);
    Task<bool> UpdateAsync(int id, Book input);
    Task<bool> DeleteAsync(int id);
}
