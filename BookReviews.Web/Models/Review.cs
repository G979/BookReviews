using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
namespace BookReviews.Web.Models;

[Index(nameof(BookId), nameof(UserId), IsUnique = true)]
public class Review
{
    public int Id { get; set; }

    [Required]
    [StringLength(2000)]
    public string Content { get; set; } = string.Empty;

    [Range(1, 5)]
    public int Rating { get; set; }

    public DateTime DateCreated  { get; set; }

    public int BookId { get; set; }

    public Book Book { get; set; } = null!;

    public string  UserId { get; set; }= string.Empty;

    public IdentityUser User { get; set; } = null!;
}