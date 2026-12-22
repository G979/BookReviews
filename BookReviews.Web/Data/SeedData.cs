using BookReviews.Web.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BookReviews.Web.Data;

public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        // Step 1. Migrate
        var db = services.GetRequiredService<ApplicationDbContext>();
        await db.Database.MigrateAsync();

        // Step 1B. Books Exist
        if (!await db.Books.AnyAsync())
        {
            db.Books.AddRange(
            new Book
            {
                Id = 1,
                Title = "Κουστούμι στο χώμα",
                Author = "Ιωάννα Καρυστιάνη",
                PublishedYear = 2000,
                Genre = "Drama"
            },
            new Book
            {
                Id = 2,
                Title = "Ο αιώνας των λαβυρίνθων",
                Author = "Ρέα Γαλανάκη",
                PublishedYear = 2002,
                Genre = "Historical fiction"
            },
            new Book
            {
                Id = 3,
                Title = "Γιατί σκότωσα την καλύτερή μου φίλη",
                Author = "Αμάντα Μιχαλοπούλου",
                PublishedYear = 2003,
                Genre = "Coming-of-age"
            },
            new Book
            {
                Id = 4,
                Title = "Αηδονόπιτα",
                Author = "Ισίδωρος Ζουργός",
                PublishedYear = 2008,
                Genre = "Historical fiction"
            },
            new Book
            {
                Id = 5,
                Title = "Ληξιπρόθεσμα δάνεια",
                Author = "Πέτρος Μάρκαρης",
                PublishedYear = 2010,
                Genre = "Crime"
            },
            new Book
            {
                Id = 6,
                Title = "Χορεύουν οι ελέφαντες",
                Author = "Σοφία Νικολαΐδου",
                PublishedYear = 2012,
                Genre = "Political fiction"
            },
            new Book
            {
                Id = 7,
                Title = "Μάρτυς μου ο Θεός",
                Author = "Μάκης Τσίτας",
                PublishedYear = 2013,
                Genre = "Satire"
            },
            new Book
            {
                Id = 8,
                Title = "Το βιβλίο της Κατερίνας",
                Author = "Αύγουστος Κορτώ",
                PublishedYear = 2013,
                Genre = "Biographical fiction"
            },
            new Book
            {
                Id = 9,
                Title = "Γκιακ",
                Author = "Δημοσθένης Παπαμάρκος",
                PublishedYear = 2014,
                Genre = "Short stories"
            },
            new Book
            {
                Id = 10,
                Title = "Νίκη",
                Author = "Χρήστος Χωμενίδης",
                PublishedYear = 2014,
                Genre = "Historical fiction"
            }
        );
            await db.SaveChangesAsync();
        }

        // Step 2. Admin role, exists?
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        if (!await roleManager.RoleExistsAsync(AppRoles.Admin))
        {
            await roleManager.CreateAsync(new IdentityRole(AppRoles.Admin));
        }

        // Step 3. Users role, exists? Create
        var config = services.GetRequiredService<IConfiguration>();
        var email = config["Seed:AdminEmail"];
        var password = config["Seed:AdminPassword"];
        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
        {
            return;
        }

        // Step 4. Find the user by email; if not found, create it
        var userManager = services.GetRequiredService<UserManager<IdentityUser>>();
        var admin = await EnsureUserAsync(userManager, email, password);

        if (!await userManager.IsInRoleAsync(admin, AppRoles.Admin))
        {
            await userManager.AddToRoleAsync(admin, AppRoles.Admin);
        }

        var reviewers = new List<IdentityUser>();

        // Step 5. Normal users (no role)
        foreach (var user in config.GetSection("Seed:Users").GetChildren())
        {
            var userEmail = user["Email"];
            var userPassword = user["Password"];
            if (string.IsNullOrEmpty(userEmail) || string.IsNullOrEmpty(userPassword)) continue;
            reviewers.Add(await EnsureUserAsync(userManager, userEmail, userPassword));
        }
        if (reviewers.Count >= 2 && !await db.Reviews.AnyAsync()) 
        {
            var george = reviewers[0];
            var maria = reviewers[1];
            var reviews = new List<Review>
            {
                new Review { BookId = 1,  UserId = george.Id, Rating = 5, Content = "Μια δυνατή ιστορία.", DateCreated = DateTime.UtcNow.AddDays(-5) },
                new Review { BookId = 2,  UserId = george.Id, Rating = 4, Content = "Καλός ρυθμός και υπέροχο φινάλε.", DateCreated = DateTime.UtcNow.AddDays(-12) },
                new Review { BookId = 3,  UserId = maria.Id,  Rating = 3, Content = "Ενδιαφέρουσες ιδέες, αλλά η μέση κουράζει λίγο.", DateCreated = DateTime.UtcNow.AddDays(-20) },
                new Review { BookId = 5,  UserId = maria.Id,  Rating = 5, Content = "Δεν μπορούσα να το αφήσω από τα χέρια μου. Το προτείνω ανεπιφύλακτα.", DateCreated = DateTime.UtcNow.AddDays(-30) },
                new Review { BookId = 7,  UserId = george.Id,  Rating = 2, Content = "Δεν με κέρδισε. Οι χαρακτήρες μου φάνηκαν επίπεδοι.", DateCreated = DateTime.UtcNow.AddDays(-45) },
                new Review { BookId = 10, UserId = maria.Id,  Rating = 4, Content = "Όμορφη γραφή και αξέχαστο σκηνικό.", DateCreated = DateTime.UtcNow.AddDays(-60) }
            };
            db.Reviews.AddRange(reviews);
            await db.SaveChangesAsync();
        }
    }

    private static async Task<IdentityUser> EnsureUserAsync(UserManager<IdentityUser> userManager, string email, string password)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user == null)
        {
            user = new IdentityUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true
            };
            var result = await userManager.CreateAsync(user, password);
            if (!result.Succeeded)
            {
                var errors = string.Join(" ", result.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"Could not create {email}: {errors}");
            }
        }
        return user;
    }
}