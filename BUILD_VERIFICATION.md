# Build Verification

Use these steps after installing the .NET 8 SDK system-wide.

## Exact SDK Verification Steps

1. Install .NET 8 SDK from Microsoft.
2. Open a terminal in the project folder:

   ```powershell
   cd "c:\Users\Areeb\Desktop\Asher Eproject\JamesThewCookery"
   ```

3. Restore NuGet packages:

   ```powershell
   dotnet restore
   ```

4. Build the project:

   ```powershell
   dotnet build
   ```

5. Apply the EF Core database migration:

   ```powershell
   dotnet ef database update
   ```

   If `dotnet ef` is not recognized, restore and run the included local EF tool:

   ```powershell
   dotnet tool restore
   dotnet tool run dotnet-ef database update
   ```

6. Run the website:

   ```powershell
   dotnet run
   ```

## Manual Browser Checks

After `dotnet run`, open the URL printed in the terminal and verify:

- Home page loads.
- Guest can view free recipes and free tips.
- Guest cannot access admin pages.
- Register creates a member account.
- Sample user can log in and access profile, subscription, all recipes/tips, own recipe CRUD, own tip CRUD, feedback, and contests.
- Sample admin can log in and access the dashboard/sidebar.
- Admin can manage users, recipes, tips, contests, contest entries, announcements, feedback, and FAQ.

## Sample Logins

- Admin: `admin@jamesthewcookery.local` / `Admin@12345!`
- User: `user@jamesthewcookery.local` / `User@12345!`

## Expected Successful Output

- `dotnet restore`: completes without package errors.
- `dotnet build`: `Build succeeded` with `0 Error(s)`.
- `dotnet ef database update`: applies `InitialCreate` or reports the database is already up to date.
- `dotnet run`: starts the ASP.NET Core app and prints a local `http://` or `https://` URL.
