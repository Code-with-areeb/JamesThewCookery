using JamesThewCookery.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace JamesThewCookery.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Recipe> Recipes => Set<Recipe>();
    public DbSet<Tip> Tips => Set<Tip>();
    public DbSet<Subscription> Subscriptions => Set<Subscription>();
    public DbSet<Feedback> Feedbacks => Set<Feedback>();
    public DbSet<Contest> Contests => Set<Contest>();
    public DbSet<ContestEntry> ContestEntries => Set<ContestEntry>();
    public DbSet<Announcement> Announcements => Set<Announcement>();
    public DbSet<FAQ> FAQs => Set<FAQ>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<ApplicationUser>()
            .Property(user => user.FullName)
            .HasMaxLength(120)
            .IsRequired();

        builder.Entity<ApplicationUser>()
            .Property(user => user.Address)
            .HasMaxLength(250);

        builder.Entity<ApplicationUser>()
            .Property(user => user.ProfileImageUrl)
            .HasMaxLength(500);

        builder.Entity<Recipe>()
            .HasOne(recipe => recipe.Author)
            .WithMany(user => user.Recipes)
            .HasForeignKey(recipe => recipe.AuthorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Tip>()
            .HasOne(tip => tip.Author)
            .WithMany(user => user.Tips)
            .HasForeignKey(tip => tip.AuthorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Subscription>()
            .Property(subscription => subscription.Price)
            .HasColumnType("decimal(10,2)");

        builder.Entity<Subscription>()
            .HasOne(subscription => subscription.User)
            .WithMany(user => user.Subscriptions)
            .HasForeignKey(subscription => subscription.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Feedback>()
            .HasOne(feedback => feedback.User)
            .WithMany(user => user.Feedbacks)
            .HasForeignKey(feedback => feedback.UserId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.Entity<ContestEntry>()
            .HasOne(entry => entry.User)
            .WithMany(user => user.ContestEntries)
            .HasForeignKey(entry => entry.UserId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.Entity<ContestEntry>()
            .HasOne(entry => entry.Contest)
            .WithMany(contest => contest.Entries)
            .HasForeignKey(entry => entry.ContestId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
