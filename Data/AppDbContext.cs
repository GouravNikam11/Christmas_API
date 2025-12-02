using Microsoft.EntityFrameworkCore;
using GaneshFestivalAPI.Entities;

namespace GaneshFestivalAPI.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<AdminUser> AdminUsers { get; set; }
    public DbSet<Advertiser> Advertisers { get; set; }
    public DbSet<Mandal> Mandals { get; set; }
    public DbSet<MandalImage> MandalImages { get; set; }
    public DbSet<MandalEvent> MandalEvents { get; set; }
    public DbSet<Advertisement> Advertisements { get; set; }
    public DbSet<AdvertisementImage> AdvertisementImages { get; set; }
    public DbSet<MandalLike> MandalLikes { get; set; }
    public DbSet<MandalView> MandalViews { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure unique constraints
        modelBuilder.Entity<AdminUser>()
            .HasIndex(u => u.Email)
            .IsUnique();

        modelBuilder.Entity<Advertiser>()
            .HasIndex(u => u.Email)
            .IsUnique();

        modelBuilder.Entity<Mandal>()
            .HasIndex(m => m.Slug)
            .IsUnique();

        modelBuilder.Entity<Advertisement>()
            .HasIndex(a => a.Slug)
            .IsUnique();

        // Composite unique constraints for genuine likes and views
        modelBuilder.Entity<MandalLike>()
            .HasIndex(ml => new { ml.MandalId, ml.UserIdentifier })
            .IsUnique();

        modelBuilder.Entity<MandalView>()
            .HasIndex(mv => new { mv.MandalId, mv.UserIdentifier })
            .IsUnique();

        // Configure cascade delete
        modelBuilder.Entity<Mandal>()
            .HasMany(m => m.Images)
            .WithOne(i => i.Mandal)
            .HasForeignKey(i => i.MandalId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Mandal>()
            .HasMany(m => m.Events)
            .WithOne(e => e.Mandal)
            .HasForeignKey(e => e.MandalId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Mandal>()
            .HasMany(m => m.Likes)
            .WithOne(l => l.Mandal)
            .HasForeignKey(l => l.MandalId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Mandal>()
            .HasMany(m => m.Views)
            .WithOne(v => v.Mandal)
            .HasForeignKey(v => v.MandalId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Advertisement>()
            .HasMany(a => a.Images)
            .WithOne(i => i.Advertisement)
            .HasForeignKey(i => i.AdvertisementId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Advertiser>()
            .HasMany(a => a.Advertisements)
            .WithOne(ad => ad.Advertiser)
            .HasForeignKey(ad => ad.AdvertiserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
} 