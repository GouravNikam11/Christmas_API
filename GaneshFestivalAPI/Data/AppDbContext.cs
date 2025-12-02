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

        // Configure cascade delete behaviors
        modelBuilder.Entity<Mandal>()
            .HasOne(m => m.CreatedByUser)
            .WithMany()
            .HasForeignKey(m => m.CreatedBy)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<MandalImage>()
            .HasOne(mi => mi.Mandal)
            .WithMany(m => m.Images)
            .HasForeignKey(mi => mi.MandalId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<MandalEvent>()
            .HasOne(me => me.Mandal)
            .WithMany(m => m.Events)
            .HasForeignKey(me => me.MandalId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Advertisement>()
            .HasOne(a => a.Advertiser)
            .WithMany()
            .HasForeignKey(a => a.AdvertiserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<AdvertisementImage>()
            .HasOne(ai => ai.Advertisement)
            .WithMany(a => a.Images)
            .HasForeignKey(ai => ai.AdvertisementId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<MandalLike>()
            .HasOne(ml => ml.Mandal)
            .WithMany()
            .HasForeignKey(ml => ml.MandalId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<MandalView>()
            .HasOne(mv => mv.Mandal)
            .WithMany()
            .HasForeignKey(mv => mv.MandalId)
            .OnDelete(DeleteBehavior.Cascade);

        // Configure unique constraints for likes and views
        modelBuilder.Entity<MandalLike>()
            .HasIndex(ml => new { ml.MandalId, ml.UserIdentifier })
            .IsUnique();

        modelBuilder.Entity<MandalView>()
            .HasIndex(mv => new { mv.MandalId, mv.UserIdentifier })
            .IsUnique();
    }
} 