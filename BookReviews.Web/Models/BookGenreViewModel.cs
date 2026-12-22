using Microsoft.AspNetCore.Mvc.Rendering;

namespace BookReviews.Web.Models;

public class BookGenreViewModel
{
    public PaginatedList<Book>? Books { get; set; }
    public SelectList? Genres { get; set; }
    public string? BookGenre  { get; set; }
    public string? SearchString { get; set; }
    public int? Year { get; set; }
    public string? SortOrder { get; set; }

}