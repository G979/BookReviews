using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace BookReviews.Web.Models;

public class ReviewFormViewModel
{
    public int BookId { get; set; }

    // Only shown on the page, never checked
    [ValidateNever]
    public string BookTitle { get; set; } = string.Empty;

    [Range(1, 5, ErrorMessage = "Choose a rating from 1 to 5.")]
    public int Rating { get; set; }

    [Display(Name = "Your review")]
    [Required]
    [StringLength(2000)]
    public string Content { get; set; } = string.Empty;
}