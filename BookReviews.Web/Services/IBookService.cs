using BookReviews.Web.Models;

namespace BookReviews.Web.Services;

public interface IBookService
{
    Task<List<Book>> GetAllAsync();
    Task<Book?> GetByIdAsync(int id);
    Task CreateAsync(Book book);
    Task<bool> UpdateAsync(int id, Book input);
    Task<bool> DeleteAsync(int id);
}
