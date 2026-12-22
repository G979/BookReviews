using System.ComponentModel.DataAnnotations;

namespace BookReviews.Web.Models;

public class BookFormViewModel
{
    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string? Author { get; set; }

    [Display(Name = "Published year")]
    [Range(1450, 2100)]
    public int PublishedYear  { get; set; }

    [RegularExpression(@"^[A-Z]+[a-zA-Z\s-]*$")]
    [Required]
    [StringLength(30)]
    public string? Genre { get; set; }

}