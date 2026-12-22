using BookReviews.Web.Models;

namespace BookReviews.Web.Services;

public interface IReviewService
{
    Task<List<Review>> GetForBookAsync(int bookId);
    Task<Review?> GetByIdAsync(int id);
    Task<ServiceResult> CreateAsync(Review review);
    Task<ServiceResult> UpdateAsync(int id, string userId, Review input);
    Task<ServiceResult> DeleteAsync(int id, string userId);
}
