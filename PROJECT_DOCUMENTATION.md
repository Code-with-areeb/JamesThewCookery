# Project Documentation

## Overview

James Thew Cookery Recipe Website is an ASP.NET Core MVC application for
publishing cooking recipes, tips, announcements, FAQ content, and contests.
It uses Entity Framework Core Code First with SQL Server LocalDB and ASP.NET
Core Identity for secure cookie authentication.

## Roles

- Guest: can browse public pages, free recipes/tips, contests, announcements,
  FAQ, and feedback.
- Member: can log in, manage profile, select a subscription, access all
  recipes/tips, and manage their own recipes/tips.
- Admin: James Thew owner account with protected management screens.

## Security

- ASP.NET Core Identity handles password hashing and authentication cookies.
- Role authorization protects admin pages.
- Member actions use `[Authorize(Roles = "Member,Admin")]`.
- Forms use antiforgery validation through MVC form tag helpers and controller
  `[ValidateAntiForgeryToken]` attributes.
- ViewModels are used for account, profile, recipe, tip, contest, feedback,
  announcement, and FAQ forms.

## Data

The app uses `ApplicationDbContext`, which extends
`IdentityDbContext<ApplicationUser>`. The first run applies migrations and seeds
roles, sample users, sample content, and a sample subscription.

## Admin Management

The admin dashboard includes links for:

- Users: enable/disable user accounts.
- Recipes and tips: edit/delete, approval toggle, free/member-only toggle.
- Contests: create/edit/delete and announce winners.
- Contest entries: review/delete submissions.
- Announcements: create/edit/delete public announcements.
- Feedback: review/delete feedback.
- FAQ: create/edit/delete FAQ entries.
