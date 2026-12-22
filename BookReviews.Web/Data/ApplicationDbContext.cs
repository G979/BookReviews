using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using BookReviews.Web.Models;

namespace BookReviews.Web.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
{

public DbSet<BookReviews.Web.Models.Book> Books { get; set; } = default!;
public DbSet<Review> Reviews { get; set; } = default!;

}
