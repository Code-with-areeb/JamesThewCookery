# James Thew Cookery Recipe Website

Complete ASP.NET Core MVC eProject for a cookery recipe website with guest,
member, and admin roles.

## Requirements

- .NET 8 SDK
- SQL Server LocalDB or SQL Server
- VS Code
- C# Dev Kit extension recommended

## Setup

```powershell
cd "c:\Users\Areeb\Desktop\Asher Eproject\JamesThewCookery"
dotnet restore
dotnet tool restore
dotnet tool run dotnet-ef database update
dotnet run
```

Open the URL shown by `dotnet run`, usually `https://localhost:7190` or
`http://localhost:5190`.

If `dotnet` is not recognized, install the .NET 8 SDK and restart VS Code or
PowerShell so the SDK is available on `PATH`.

## Required .NET 8 SDK Verification Steps

1. Install .NET 8 SDK.
2. Open terminal in project folder:
   ```powershell
   cd "c:\Users\Areeb\Desktop\Asher Eproject\JamesThewCookery"
   ```
3. Run `dotnet restore`.
4. Run `dotnet build`.
5. Run `dotnet ef database update`.
6. Run `dotnet run`.

If `dotnet ef` is not recognized, run:

```powershell
dotnet tool restore
dotnet tool run dotnet-ef database update
```

## Database

Default connection string in `appsettings.json`:

```json
"Server=(localdb)\\mssqllocaldb;Database=JamesThewCookeryDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
```

To use full SQL Server, replace the server/database portion with your SQL Server
instance and run `dotnet tool run dotnet-ef database update`.

## Sample Logins

- Admin: `admin@jamesthewcookery.local` / `Admin@12345!`
- User: `user@jamesthewcookery.local` / `User@12345!`

## Features

- Guest access to home page, free recipes, free tips, announcements, FAQ,
  feedback form, and contest entry.
- Member registration, login, logout, profile view/edit, subscription selection,
  own recipe CRUD, own tip CRUD, all recipe/tip access, feedback, and contests.
- Admin dashboard/sidebar for users, recipes, tips, contests, contest entries,
  announcements, feedback, and FAQ.
- Admin can mark recipes/tips as free or members-only and toggle approval.
- Admin can create contests and announce winners.
- Simulated subscription plans: monthly `$10`, yearly `$100`.
- Bootstrap 5 responsive layout with role-aware navigation.

## Project Structure

- `Controllers`: MVC controllers for public, member, and admin workflows.
- `Models`: EF Core entities and Identity user model.
- `ViewModels`: form-specific models for validation and safe binding.
- `Views`: Razor UI for Bootstrap pages, forms, tables, and cards.
- `Data`: EF Core `ApplicationDbContext`, design-time factory, and seed data.
- `Migrations`: initial Code First migration for SQL Server.
- `wwwroot`: site CSS.

## Verification Checklist

Run:

```powershell
dotnet restore
dotnet tool restore
dotnet build
dotnet tool run dotnet-ef database update
dotnet run
```

Then verify:

- Home page loads.
- Guest sees only free recipes/tips.
- Guest can submit contest entries and feedback.
- Register creates a member account.
- Member can select a subscription.
- Member can create, update, and delete own recipes/tips.
- Member can view all recipes/tips after login.
- Admin login redirects to dashboard.
- Admin pages reject non-admin users.
- Admin can manage users, recipes, tips, contests, entries, announcements,
  feedback, and FAQ.
