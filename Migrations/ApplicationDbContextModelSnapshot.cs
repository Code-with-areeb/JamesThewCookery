using System;
using JamesThewCookery.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

#nullable disable

namespace JamesThewCookery.Migrations;

[DbContext(typeof(ApplicationDbContext))]
partial class ApplicationDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
        modelBuilder
            .HasAnnotation("ProductVersion", "8.0.0")
            .HasAnnotation("Relational:MaxIdentifierLength", 128);

        SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder);

        modelBuilder.Entity("JamesThewCookery.Models.Announcement", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
            b.Property<bool>("IsActive").HasColumnType("bit");
            b.Property<string>("Message").IsRequired().HasColumnType("nvarchar(max)");
            b.Property<DateTime>("PublishedAt").HasColumnType("datetime2");
            b.Property<string>("Title").IsRequired().HasMaxLength(150).HasColumnType("nvarchar(150)");
            b.HasKey("Id");
            b.ToTable("Announcements");
        });

        modelBuilder.Entity("JamesThewCookery.Models.ApplicationUser", b =>
        {
            b.Property<string>("Id").HasColumnType("nvarchar(450)");
            b.Property<int>("AccessFailedCount").HasColumnType("int");
            b.Property<string>("Address").HasMaxLength(250).HasColumnType("nvarchar(250)");
            b.Property<string>("ConcurrencyStamp").IsConcurrencyToken().HasColumnType("nvarchar(max)");
            b.Property<DateTime>("CreatedAt").HasColumnType("datetime2");
            b.Property<string>("Email").HasMaxLength(256).HasColumnType("nvarchar(256)");
            b.Property<bool>("EmailConfirmed").HasColumnType("bit");
            b.Property<string>("FullName").IsRequired().HasMaxLength(120).HasColumnType("nvarchar(120)");
            b.Property<bool>("IsActive").HasColumnType("bit");
            b.Property<bool>("LockoutEnabled").HasColumnType("bit");
            b.Property<DateTimeOffset?>("LockoutEnd").HasColumnType("datetimeoffset");
            b.Property<string>("NormalizedEmail").HasMaxLength(256).HasColumnType("nvarchar(256)");
            b.Property<string>("NormalizedUserName").HasMaxLength(256).HasColumnType("nvarchar(256)");
            b.Property<string>("PasswordHash").HasColumnType("nvarchar(max)");
            b.Property<string>("PhoneNumber").HasColumnType("nvarchar(max)");
            b.Property<bool>("PhoneNumberConfirmed").HasColumnType("bit");
            b.Property<string>("ProfileImageUrl").HasMaxLength(500).HasColumnType("nvarchar(500)");
            b.Property<string>("SecurityStamp").HasColumnType("nvarchar(max)");
            b.Property<bool>("TwoFactorEnabled").HasColumnType("bit");
            b.Property<string>("UserName").HasMaxLength(256).HasColumnType("nvarchar(256)");
            b.HasKey("Id");
            b.HasIndex("NormalizedEmail").HasDatabaseName("EmailIndex");
            b.HasIndex("NormalizedUserName").IsUnique().HasDatabaseName("UserNameIndex").HasFilter("[NormalizedUserName] IS NOT NULL");
            b.ToTable("AspNetUsers", (string)null);
        });

        modelBuilder.Entity("JamesThewCookery.Models.Contest", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
            b.Property<string>("Description").IsRequired().HasColumnType("nvarchar(max)");
            b.Property<DateTime>("EndsAt").HasColumnType("datetime2");
            b.Property<DateTime>("StartsAt").HasColumnType("datetime2");
            b.Property<int>("Status").HasColumnType("int");
            b.Property<string>("Title").IsRequired().HasMaxLength(150).HasColumnType("nvarchar(150)");
            b.Property<string>("WinnerName").HasMaxLength(150).HasColumnType("nvarchar(150)");
            b.HasKey("Id");
            b.ToTable("Contests");
        });

        modelBuilder.Entity("JamesThewCookery.Models.ContestEntry", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
            b.Property<int>("ContestId").HasColumnType("int");
            b.Property<string>("EntryDescription").IsRequired().HasColumnType("nvarchar(max)");
            b.Property<string>("ParticipantEmail").HasMaxLength(256).HasColumnType("nvarchar(256)");
            b.Property<string>("ParticipantName").IsRequired().HasMaxLength(120).HasColumnType("nvarchar(120)");
            b.Property<DateTime>("SubmittedAt").HasColumnType("datetime2");
            b.Property<string>("UserId").HasColumnType("nvarchar(450)");
            b.HasKey("Id");
            b.HasIndex("ContestId");
            b.HasIndex("UserId");
            b.ToTable("ContestEntries");
        });

        modelBuilder.Entity("JamesThewCookery.Models.FAQ", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
            b.Property<string>("Answer").IsRequired().HasColumnType("nvarchar(max)");
            b.Property<int>("DisplayOrder").HasColumnType("int");
            b.Property<bool>("IsActive").HasColumnType("bit");
            b.Property<string>("Question").IsRequired().HasMaxLength(200).HasColumnType("nvarchar(200)");
            b.HasKey("Id");
            b.ToTable("FAQs");
        });

        modelBuilder.Entity("JamesThewCookery.Models.Feedback", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
            b.Property<DateTime>("CreatedAt").HasColumnType("datetime2");
            b.Property<string>("Email").HasMaxLength(256).HasColumnType("nvarchar(256)");
            b.Property<string>("Message").IsRequired().HasColumnType("nvarchar(max)");
            b.Property<string>("Name").IsRequired().HasMaxLength(120).HasColumnType("nvarchar(120)");
            b.Property<string>("UserId").HasColumnType("nvarchar(450)");
            b.HasKey("Id");
            b.HasIndex("UserId");
            b.ToTable("Feedbacks");
        });

        modelBuilder.Entity("JamesThewCookery.Models.Recipe", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
            b.Property<string>("AuthorId").IsRequired().HasColumnType("nvarchar(450)");
            b.Property<DateTime>("CreatedAt").HasColumnType("datetime2");
            b.Property<string>("Description").IsRequired().HasMaxLength(500).HasColumnType("nvarchar(500)");
            b.Property<string>("ImageUrl").HasMaxLength(500).HasColumnType("nvarchar(500)");
            b.Property<string>("Ingredients").IsRequired().HasColumnType("nvarchar(max)");
            b.Property<string>("Instructions").IsRequired().HasColumnType("nvarchar(max)");
            b.Property<bool>("IsApproved").HasColumnType("bit");
            b.Property<bool>("IsFree").HasColumnType("bit");
            b.Property<string>("Title").IsRequired().HasMaxLength(150).HasColumnType("nvarchar(150)");
            b.Property<DateTime?>("UpdatedAt").HasColumnType("datetime2");
            b.HasKey("Id");
            b.HasIndex("AuthorId");
            b.ToTable("Recipes");
        });

        modelBuilder.Entity("JamesThewCookery.Models.Subscription", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
            b.Property<DateTime>("ExpiresAt").HasColumnType("datetime2");
            b.Property<bool>("IsActive").HasColumnType("bit");
            b.Property<int>("Plan").HasColumnType("int");
            b.Property<decimal>("Price").HasColumnType("decimal(10,2)");
            b.Property<DateTime>("StartedAt").HasColumnType("datetime2");
            b.Property<string>("UserId").IsRequired().HasColumnType("nvarchar(450)");
            b.HasKey("Id");
            b.HasIndex("UserId");
            b.ToTable("Subscriptions");
        });

        modelBuilder.Entity("JamesThewCookery.Models.Tip", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
            b.Property<string>("AuthorId").IsRequired().HasColumnType("nvarchar(450)");
            b.Property<string>("Content").IsRequired().HasColumnType("nvarchar(max)");
            b.Property<DateTime>("CreatedAt").HasColumnType("datetime2");
            b.Property<bool>("IsApproved").HasColumnType("bit");
            b.Property<bool>("IsFree").HasColumnType("bit");
            b.Property<string>("Title").IsRequired().HasMaxLength(150).HasColumnType("nvarchar(150)");
            b.Property<DateTime?>("UpdatedAt").HasColumnType("datetime2");
            b.HasKey("Id");
            b.HasIndex("AuthorId");
            b.ToTable("Tips");
        });

        modelBuilder.Entity("Microsoft.AspNetCore.Identity.IdentityRole", b =>
        {
            b.Property<string>("Id").HasColumnType("nvarchar(450)");
            b.Property<string>("ConcurrencyStamp").IsConcurrencyToken().HasColumnType("nvarchar(max)");
            b.Property<string>("Name").HasMaxLength(256).HasColumnType("nvarchar(256)");
            b.Property<string>("NormalizedName").HasMaxLength(256).HasColumnType("nvarchar(256)");
            b.HasKey("Id");
            b.HasIndex("NormalizedName").IsUnique().HasDatabaseName("RoleNameIndex").HasFilter("[NormalizedName] IS NOT NULL");
            b.ToTable("AspNetRoles", (string)null);
        });

        modelBuilder.Entity("Microsoft.AspNetCore.Identity.IdentityRoleClaim<string>", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
            b.Property<string>("ClaimType").HasColumnType("nvarchar(max)");
            b.Property<string>("ClaimValue").HasColumnType("nvarchar(max)");
            b.Property<string>("RoleId").IsRequired().HasColumnType("nvarchar(450)");
            b.HasKey("Id");
            b.HasIndex("RoleId");
            b.ToTable("AspNetRoleClaims", (string)null);
        });

        modelBuilder.Entity("Microsoft.AspNetCore.Identity.IdentityUserClaim<string>", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
            b.Property<string>("ClaimType").HasColumnType("nvarchar(max)");
            b.Property<string>("ClaimValue").HasColumnType("nvarchar(max)");
            b.Property<string>("UserId").IsRequired().HasColumnType("nvarchar(450)");
            b.HasKey("Id");
            b.HasIndex("UserId");
            b.ToTable("AspNetUserClaims", (string)null);
        });

        modelBuilder.Entity("Microsoft.AspNetCore.Identity.IdentityUserLogin<string>", b =>
        {
            b.Property<string>("LoginProvider").HasColumnType("nvarchar(450)");
            b.Property<string>("ProviderKey").HasColumnType("nvarchar(450)");
            b.Property<string>("ProviderDisplayName").HasColumnType("nvarchar(max)");
            b.Property<string>("UserId").IsRequired().HasColumnType("nvarchar(450)");
            b.HasKey("LoginProvider", "ProviderKey");
            b.HasIndex("UserId");
            b.ToTable("AspNetUserLogins", (string)null);
        });

        modelBuilder.Entity("Microsoft.AspNetCore.Identity.IdentityUserRole<string>", b =>
        {
            b.Property<string>("UserId").HasColumnType("nvarchar(450)");
            b.Property<string>("RoleId").HasColumnType("nvarchar(450)");
            b.HasKey("UserId", "RoleId");
            b.HasIndex("RoleId");
            b.ToTable("AspNetUserRoles", (string)null);
        });

        modelBuilder.Entity("Microsoft.AspNetCore.Identity.IdentityUserToken<string>", b =>
        {
            b.Property<string>("UserId").HasColumnType("nvarchar(450)");
            b.Property<string>("LoginProvider").HasColumnType("nvarchar(450)");
            b.Property<string>("Name").HasColumnType("nvarchar(450)");
            b.Property<string>("Value").HasColumnType("nvarchar(max)");
            b.HasKey("UserId", "LoginProvider", "Name");
            b.ToTable("AspNetUserTokens", (string)null);
        });

        modelBuilder.Entity("JamesThewCookery.Models.ContestEntry", b =>
        {
            b.HasOne("JamesThewCookery.Models.Contest", "Contest")
                .WithMany("Entries")
                .HasForeignKey("ContestId")
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();

            b.HasOne("JamesThewCookery.Models.ApplicationUser", "User")
                .WithMany("ContestEntries")
                .HasForeignKey("UserId")
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity("JamesThewCookery.Models.Feedback", b =>
        {
            b.HasOne("JamesThewCookery.Models.ApplicationUser", "User")
                .WithMany("Feedbacks")
                .HasForeignKey("UserId")
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity("JamesThewCookery.Models.Recipe", b =>
        {
            b.HasOne("JamesThewCookery.Models.ApplicationUser", "Author")
                .WithMany("Recipes")
                .HasForeignKey("AuthorId")
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();
        });

        modelBuilder.Entity("JamesThewCookery.Models.Subscription", b =>
        {
            b.HasOne("JamesThewCookery.Models.ApplicationUser", "User")
                .WithMany("Subscriptions")
                .HasForeignKey("UserId")
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();
        });

        modelBuilder.Entity("JamesThewCookery.Models.Tip", b =>
        {
            b.HasOne("JamesThewCookery.Models.ApplicationUser", "Author")
                .WithMany("Tips")
                .HasForeignKey("AuthorId")
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();
        });

        modelBuilder.Entity("Microsoft.AspNetCore.Identity.IdentityRoleClaim<string>", b =>
        {
            b.HasOne("Microsoft.AspNetCore.Identity.IdentityRole", null)
                .WithMany()
                .HasForeignKey("RoleId")
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();
        });

        modelBuilder.Entity("Microsoft.AspNetCore.Identity.IdentityUserClaim<string>", b =>
        {
            b.HasOne("JamesThewCookery.Models.ApplicationUser", null)
                .WithMany()
                .HasForeignKey("UserId")
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();
        });

        modelBuilder.Entity("Microsoft.AspNetCore.Identity.IdentityUserLogin<string>", b =>
        {
            b.HasOne("JamesThewCookery.Models.ApplicationUser", null)
                .WithMany()
                .HasForeignKey("UserId")
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();
        });

        modelBuilder.Entity("Microsoft.AspNetCore.Identity.IdentityUserRole<string>", b =>
        {
            b.HasOne("Microsoft.AspNetCore.Identity.IdentityRole", null)
                .WithMany()
                .HasForeignKey("RoleId")
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();

            b.HasOne("JamesThewCookery.Models.ApplicationUser", null)
                .WithMany()
                .HasForeignKey("UserId")
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();
        });

        modelBuilder.Entity("Microsoft.AspNetCore.Identity.IdentityUserToken<string>", b =>
        {
            b.HasOne("JamesThewCookery.Models.ApplicationUser", null)
                .WithMany()
                .HasForeignKey("UserId")
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();
        });
    }
}
