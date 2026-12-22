namespace BookReviews.Web.Models;

public class BookDetailsViewModel
{
    public Book Book { get; set; } = null!;
    public List<Review> Reviews { get; set; } = new();
    public string? CurrentUserId { get; set; }

    // null when the book has no reviews yet
    public double? AverageRating => Reviews.Count == 0 ? null : Reviews.Average(r => r.Rating);

    // true when the logged-in user already reviewed this book
    public bool HasReviewed => CurrentUserId != null && Reviews.Any(r => r.UserId == CurrentUserId);
}