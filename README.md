# BookReviews

A book reviews web app built with **ASP.NET Core 10 MVC**, **ASP.NET Core Identity** and **EF Core (Code-First, SQLite)**.
Users browse books and write reviews; an admin manages the book catalogue.

## How to run

Requirements: [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
cd BookReviews.Web
dotnet run
```

Open the URL shown in the terminal (for example `https://localhost:7xxx`).

On the first start the app **creates the SQLite database (`app.db`), applies the migrations and seeds sample data** automatically. No `dotnet ef` command is needed. To start over with a clean database, stop the app and delete `app.db`.

### Test accounts (Development)

| Role | Email | Password |
|---|---|---|
| Admin | `admin@bookreviews.local` | `Admin123!` |
| User | `georgeTest@bookreviews.local` | `User123!` |
| User | `mariaTest@bookreviews.local` | `User123!` |

You can also register a new account (email confirmation is turned off).

## What is implemented

**Accounts and roles**
- Register and log in with ASP.NET Core Identity.
- An `Admin` role, created by the seed. Only admins can create, edit and delete books (`[Authorize(Roles = "Admin")]`, and the buttons are hidden for other users).

**Books**
- Book list with search by title, a genre filter, a year filter, sorting (title A–Z / Z–A, newest / oldest) and paging (5 per page). Filters and sorting are kept when you change page.
- Book details page with the reviews, the average rating and the number of reviews.
- Create and edit forms use a ViewModel (`BookFormViewModel`) to prevent overposting.

**Reviews**
- Anyone can read reviews; only logged-in users can write one.
- Users can edit and delete **only their own** reviews. The owner check runs on the server (in `ReviewService` and in the Edit GET action), not only in the view. Other users get "Access denied".
- **One review per user per book**, enforced twice: the service checks first and shows a clear message, and a unique database index on `(BookId, UserId)` catches two requests at the same moment.
- Validation: rating 1–5, text required (max 2000 characters). `UserId` and `DateCreated` are set by the server, never by the form.
- Deleting a book also deletes its reviews (cascade delete).

**Seed data**
10 Greek novels, the 3 accounts above and 6 sample reviews. The seed is idempotent: it only adds what is missing, so restarting the app never creates duplicates.

## Project structure

```
BookReviews.Web/
  Controllers/   BooksController, ReviewsController (HTTP only, no data access)
  Services/      BookService, ReviewService, ServiceResult (business rules, EF Core queries)
  Data/          ApplicationDbContext, SeedData, AppRoles, Migrations/
  Models/        Entities (Book, Review) and ViewModels
  Views/         Razor views
BookReviews.Tests/  xUnit test project
```

Controllers call services through interfaces registered with dependency injection (`AddScoped`). The services return a small `ServiceResult` (`Success`, `NotFound`, `Forbidden`, `Conflict`), and the controller turns it into the right page or status.

## Not implemented yet

Because of the available time I focused on the MVC application. These parts of the assignment are **not** done:

- Like / dislike votes on reviews (`ReviewVote`)
- The REST API (`/api/books`, `/api/reviews`, …) with DTOs, token authentication and ProblemDetails
- OpenAPI (`AddOpenApi` / `MapOpenApi`)
- Unit tests (the xUnit project is set up, but has no real tests yet)
- The rating filter on the book list (the average rating is shown on each book's page)

## Notes

- **Search is case-sensitive for Greek text.** SQLite's built-in `UPPER()` / `LIKE` only handle English letters, so "Νίκη" finds the book but "νίκη" does not. English titles behave the same way with this query. A real database such as SQL Server with a case-insensitive collation would remove this limitation.
- Relationships use EF Core conventions (`Review.BookId` + `Review.Book`, `Review.UserId` + `Review.User`); the unique index uses the `[Index]` attribute. The generated migration shows two cascade foreign keys and the unique index.
- Dates are stored in UTC and shown in local time.

## AI use

I used an AI assistant (Claude) as a guide and code reviewer while building this project, and parts of the code (for example `Services/ReviewService.cs` and the review controller and views) were written with its help. I followed the Microsoft Learn tutorials (MvcMovie, Contoso University, EF Core docs) as my main reference, reviewed and tested all the code, and can explain every part of it.

## References

The Microsoft Learn articles I studied and followed to build this project.

**MvcMovie tutorial (ASP.NET Core MVC)**
- [Get started with ASP.NET Core MVC](https://learn.microsoft.com/en-us/aspnet/core/tutorials/first-mvc-app/start-mvc?view=aspnetcore-10.0): project setup
- [Part 4, add a model](https://learn.microsoft.com/en-us/aspnet/core/tutorials/first-mvc-app/adding-model?view=aspnetcore-10.0): scaffolding the `Book` controller and views
- [Part 5, work with a database](https://learn.microsoft.com/en-us/aspnet/core/tutorials/first-mvc-app/working-with-sql?view=aspnetcore-10.0): seeding data at startup
- [Part 6, controller methods and views](https://learn.microsoft.com/en-us/aspnet/core/tutorials/first-mvc-app/controller-methods-views?view=aspnetcore-10.0): overposting and ViewModels
- [Part 7, add search](https://learn.microsoft.com/en-us/aspnet/core/tutorials/first-mvc-app/search?view=aspnetcore-10.0): search, genre filter and the list ViewModel
- [Part 8, add a new field](https://learn.microsoft.com/en-us/aspnet/core/tutorials/first-mvc-app/new-field?view=aspnetcore-10.0): Code-First migrations

**Identity and authorization**
- [Introduction to Identity on ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/identity?view=aspnetcore-10.0): register and log in
- [Account confirmation and password recovery](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/accconfirm?view=aspnetcore-10.0): `RequireConfirmedAccount`
- [Role-based authorization](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/roles?view=aspnetcore-10.0): the Admin role
- [Simple authorization](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/simple?view=aspnetcore-10.0): `[Authorize]` on the reviews controller
- [Create an app with user data protected by authorization](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/secure-data?view=aspnetcore-10.0): seeding users, `UserManager.GetUserId(User)`, the owner check and `Forbid()`
- [Resource-based authorization](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/resourcebased?view=aspnetcore-10.0): why `[Authorize]` alone can't check "is this my review"
- [Prevent Cross-Site Request Forgery (XSRF/CSRF) attacks](https://learn.microsoft.com/en-us/aspnet/core/security/anti-request-forgery?view=aspnetcore-10.0): `[ValidateAntiForgeryToken]` on every POST

**Architecture and MVC**
- [Common web application architectures](https://learn.microsoft.com/en-us/dotnet/architecture/modern-web-apps-azure/common-web-application-architectures): controllers → services → data access
- [Dependency injection in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/dependency-injection?view=aspnetcore-10.0): registering the services with `AddScoped`
- [Dependency injection into controllers](https://learn.microsoft.com/en-us/aspnet/core/mvc/controllers/dependency-injection?view=aspnetcore-10.0): constructor injection
- [Model binding](https://learn.microsoft.com/en-us/aspnet/core/mvc/models/model-binding?view=aspnetcore-10.0): how form, route and query values reach the actions
- [Model validation](https://learn.microsoft.com/en-us/aspnet/core/mvc/models/validation?view=aspnetcore-10.0): validation attributes and non-nullable properties
- [ValidateNeverAttribute](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.modelbinding.validation.validateneverattribute): the display-only book title in the review form
- [Tag Helpers in forms](https://learn.microsoft.com/en-us/aspnet/core/mvc/views/working-with-forms?view=aspnetcore-10.0): select and textarea fields
- [Develop ASP.NET Core apps using a file watcher](https://learn.microsoft.com/en-us/aspnet/core/tutorials/dotnet-watch?view=aspnetcore-10.0): `dotnet watch`

**EF Core (Contoso University tutorial and EF Core docs)**
- [Get started with EF Core in an ASP.NET MVC web app](https://learn.microsoft.com/en-us/aspnet/core/data/ef-mvc/intro?view=aspnetcore-10.0): the Contoso University series
- [Implement CRUD](https://learn.microsoft.com/en-us/aspnet/core/data/ef-mvc/crud?view=aspnetcore-10.0): the update pattern, protection against overposting, delete with POST, `AddModelError`
- [Add Sort, Filter, Paging](https://learn.microsoft.com/en-us/aspnet/core/data/ef-mvc/sort-filter-page?view=aspnetcore-10.0): sorting and `PaginatedList<T>`
- [Read related data](https://learn.microsoft.com/en-us/aspnet/core/data/ef-mvc/read-related-data?view=aspnetcore-10.0): loading a book with its reviews
- [Creating and configuring a model](https://learn.microsoft.com/en-us/ef/core/modeling/): conventions, data annotations and the Fluent API
- [One-to-many relationships](https://learn.microsoft.com/en-us/ef/core/modeling/relationships/one-to-many): Book → Reviews
- [Conventions for relationship discovery](https://learn.microsoft.com/en-us/ef/core/modeling/relationships/conventions): foreign keys and cascade delete by convention
- [Indexes](https://learn.microsoft.com/en-us/ef/core/modeling/indexes): the unique `(BookId, UserId)` index
- [Entity properties](https://learn.microsoft.com/en-us/ef/core/modeling/entity-properties): required and optional properties
- [Cascade delete](https://learn.microsoft.com/en-us/ef/core/saving/cascade-delete): deleting a book deletes its reviews
- [Basic SaveChanges](https://learn.microsoft.com/en-us/ef/core/saving/basic): adding, updating and deleting data
- [Eager loading of related data](https://learn.microsoft.com/en-us/ef/core/querying/related-data/eager): `Include` for the reviewer and the book
- [Efficient querying](https://learn.microsoft.com/en-us/ef/core/performance/efficient-querying): `AsNoTracking` and filtering in the database
- [Collations and case sensitivity](https://learn.microsoft.com/en-us/ef/core/miscellaneous/collations-and-case-sensitivity): why the search is case-sensitive for Greek
- [SQLite function mappings](https://learn.microsoft.com/en-us/ef/core/providers/sqlite/functions): how string methods are translated for SQLite

**C# and .NET**
- [Enumeration types](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/enum): `ServiceResult`
- [DateTime.ToLocalTime](https://learn.microsoft.com/en-us/dotnet/api/system.datetime.tolocaltime): showing UTC dates in local time
