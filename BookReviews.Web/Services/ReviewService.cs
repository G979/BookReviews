using BookReviews.Web.Models;
using BookReviews.Web.Data;
using Microsoft.EntityFrameworkCore;

namespace BookReviews.Web.Services;

public class ReviewService : IReviewService
{
    private readonly ApplicationDbContext _context;

    public ReviewService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Review>> GetForBookAsync(int bookId)
    {
        return await _context.Reviews
            .AsNoTracking()
            .Include(r => r.User)
            .Where(r => r.BookId == bookId)
            .OrderByDescending(r => r.DateCreated)
            .ToListAsync();
    }

    public async Task<Review?> GetByIdAsync(int id)
    {
        return await _context.Reviews
            .AsNoTracking()
            .Include(r => r.Book)
            .FirstOrDefaultAsync(m => m.Id == id);
    }

    public async Task<ServiceResult> CreateAsync(Review review)
    {
        // 1. The book must exist
        if (!await _context.Books.AnyAsync(b => b.Id == review.BookId))
        {
            return ServiceResult.NotFound;
        }

        // 2. One review per user per book
        if (await _context.Reviews.AnyAsync(r => r.BookId == review.BookId && r.UserId == review.UserId))
        {
            return ServiceResult.Conflict;
        }

        // 3. The server sets the date
        review.DateCreated = DateTime.UtcNow;

        // 4. Save. The unique index catches two requests at the same moment
        _context.Reviews.Add(review);
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return ServiceResult.Conflict;
        }

        // 5. Done. EF has filled in review.Id
        return ServiceResult.Success;
    }

    public async Task<ServiceResult> UpdateAsync(int id, string userId, Review input)
    {
        var review = await _context.Reviews.FindAsync(id);
        if (review == null)
        {
            return ServiceResult.NotFound;
        }

        // Only the author can edit
        if (review.UserId != userId)
        {
            return ServiceResult.Forbidden;
        }

        // Copy only what the user may change
        review.Content = input.Content;
        review.Rating = input.Rating;
        await _context.SaveChangesAsync();
        return ServiceResult.Success;
    }

    public async Task<ServiceResult> DeleteAsync(int id, string userId)
    {
        var review = await _context.Reviews.FindAsync(id);
        if (review == null)
        {
            return ServiceResult.NotFound;
        }

        // Only the author can delete
        if (review.UserId != userId)
        {
            return ServiceResult.Forbidden;
        }

        _context.Reviews.Remove(review);
        await _context.SaveChangesAsync();
        return ServiceResult.Success;
    }
}