using BookReviews.Web.Models;

namespace BookReviews.Web.Services;


public interface IBookService

{
    Task<List<string>> GetGenresAsync();
    Task<PaginatedList<Book>> SearchAsync(string? searchString, string? bookGenre, int? year, string? sortOrder, int pageNumber, int pageSize);
    Task<Book?> GetByIdAsync(int id);
    Task CreateAsync(Book book);
    Task<bool> UpdateAsync(int id, Book input);
    Task<bool> DeleteAsync(int id);
}
