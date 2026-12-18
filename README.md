# E-sports Betting Application

An ASP.NET Core MVC web application for betting virtual tokens on esports matches. Users register, browse teams and upcoming matches, place bets on the team they think will win and follow their bets until the result is in. Administrators manage teams, tournaments and matches from their own area and enter match results, which pays out the winning bets automatically.

The project started as the ASP.NET Fundamentals exam and was extended for ASP.NET Advanced with an Admin area, roles, tournaments, match results with payouts, search and pagination, custom error pages and unit tests.


## --Features--

1. Users and roles
- Register, log in and log out with ASP.NET Identity.

- Two roles: `User` (every registered account) and `Administrator` (seeded account).

- Every new user starts with 5000 tokens in their wallet.

- Profile page with the user's email, wallet balance and number of bets.

2. Matches (Events page)
- All matches with their tournament, date and location.

- Search by team, tournament or location, filter by tournament and page through the results (5 per page). The search and filter are kept when changing pages.

- Open matches have a "Place Bet" button. Finished matches show the winner instead.

3. Betting (CRUD)
- Create: bet on one of the two teams in an open match. The amount is taken from the wallet.

- Read: "My Bets" lists the user's bets with their status: Pending, Won or Lost.

- Update: change the team or amount while the match is open. Only the difference is charged or refunded.

- Delete: cancel a bet while the match is open and get the full amount back.

- Users can only see and change their own bets.

4. Teams
- Teams page with all teams ordered by ranking.

5. Admin area (Administrator role only)
- Dashboard with totals for users, teams, tournaments, matches, bets and tokens bet.

- Teams: create, edit and delete. Team names are unique, and a team that still has matches can't be deleted.

- Tournaments: create, edit and delete. The end date can't be before the start date, names are unique, the dates can't be changed so that a match falls outside them, and a tournament with matches can't be deleted.

- Matches: create, edit and delete. The two teams must be different, the date must be inside the tournament's dates, and the teams can't be changed once a match has bets. Deleting a match refunds all of its bets.

- Match results: the administrator picks the winner. Every winning bet is paid back 2 times its amount, and the match and its bets are locked from then on.

6. Error pages
- Custom 404 page for unknown addresses and a custom 500 page for server errors.


## --Architecture--

The application follows the MVC pattern with a separate service layer, so controllers stay thin and all business rules live in one place.

- `Models` - entities: `User` (extends `IdentityUser`), `Team`, `Tournament`, `Match` and `Bet`.

- `Data` - `ApplicationDbContext` and `Configurations`, with one Fluent API configuration per entity (relationships, delete behaviour, unique indexes and seed data).

- `Migrations` - EF Core migrations that build and seed the database.

- `ViewModels` - the models passed to and from the views, so entities are never exposed to the front-end. `PagedViewModel` is a base class for paged lists, and `MatchListViewModel` extends it with the search and filter values.

- `Services` - business logic and data access, each with an interface in `Services/Contracts`, registered through Dependency Injection in `Program.cs`:
  - `MatchService` - match list with search, filter and paging, match CRUD with validation, results and payouts.
  - `BetService` - placing, editing and cancelling bets with wallet updates and ownership checks.
  - `TeamService` - team CRUD with unique names.
  - `TournamentService` - tournament CRUD with date checks.
  - `DashboardService` - statistics for the admin dashboard.
  - `AccountService` - the user's profile.

- `Controllers` - `Home` (home page and error pages), `Matches`, `Teams`, `Bets` and `Account`.

- `Areas/Admin` - the administrator area. `AdminController` is an abstract base controller with `[Area("Admin")]` and `[Authorize(Roles = "Administrator")]`, and `Dashboard`, `Matches`, `Teams` and `Tournaments` inherit from it.

- `Views` - Razor views with a shared layout, partial views (`_Navbar`, `_Footer`, `_Pagination`, `_BetFormFields` and a form-fields partial for each admin form) and sections for page scripts.

- `Common` - shared constants: role names and the betting payout multiplier.

- `Exam.Tests` - the unit test project.


## --Design Decisions--

- Services return an error message, or `null` on success, so the controller can show the exact reason on the form without exceptions for normal validation cases.

- Every change to a wallet happens inside the service together with the bet change and is saved in one `SaveChangesAsync` call, so balances and bets can't get out of sync.

- A match result is final. Once a match has a winner it can't be edited or deleted, and its bets can't be changed, so payouts are never made twice.

- Delete behaviour is set explicitly: deleting a match removes its bets (after refunding them), while teams and tournaments with matches are protected with `Restrict`.

- All admin pages live in one Area with a shared base controller, so the role check is written once.


## --Validation and Security--

- Client-side: jQuery Validation Unobtrusive on every form, through `_ValidationScriptsPartial`.

- Server-side: data annotations on the view models (`Required`, `StringLength`, `Range`) plus business checks in the services (teams and tournaments exist, dates are valid, enough tokens, the bet belongs to the user, the match is still open).

- Database: required columns, maximum lengths, foreign keys and a unique index on team names, all set through the entity configurations.

- CSRF: every POST action has `[ValidateAntiForgeryToken]`.

- XSS: all output goes through Razor encoding, and no view writes raw HTML.

- SQL injection: all data access goes through EF Core LINQ queries, which are parameterized.

- Parameter tampering: bets are always loaded by both their id and the current user's id, the chosen team is checked against the match, and the admin pages require the Administrator role.

- Packages are kept on patched versions.


## --Seeding--

The migrations seed everything needed to try the application:

- 4 teams, 2 tournaments (Winter Split and Spring Split) and 8 upcoming matches.

- The `Administrator` and `User` roles.

- An administrator account:
  - Email: `admin@esports.com`
  - Password: `Admin123!`


## --Unit Tests--

`Exam.Tests` is an xUnit project that tests all six services against the EF Core in-memory database, which is created with the same seed data as the real one.

- 61 tests covering search and paging, every validation rule, wallet charges and refunds, payouts, bet ownership and the protection of finished matches.

- 100% line and branch coverage of the service layer.

Run the tests from the solution folder:

`dotnet test`

To collect coverage:

`dotnet test --collect:"XPlat Code Coverage"`


## --Technologies Used--

- ASP.NET Core MVC (.NET 10)

- Entity Framework Core with SQL Server

- ASP.NET Identity with roles

- Razor views, partial views and sections

- Bootstrap and custom responsive CSS

- jQuery Validation

- xUnit and the EF Core in-memory provider


## --How to Run the Project--

1. Clone the repository.

2. Open `Exam.slnx` in Visual Studio 2022 or later (or use the .NET 10 SDK from the command line).

3. Update the connection string `DefaultConnection` in `Exam/appsettings.json` to point to your SQL Server instance, for example:
`Server=.\SQLEXPRESS;Database=EsportsLeagueDB;Integrated Security=True;TrustServerCertificate=True;MultipleActiveResultSets=true`

4. Create the database by running `Update-Database` in the Package Manager Console, or `dotnet ef database update` from the `Exam` project folder.

5. Start the application and log in with the seeded administrator account, or register a new user.

No other environment variables are required.
