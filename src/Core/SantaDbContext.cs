using Microsoft.EntityFrameworkCore;

namespace VictorFrye.SecretSanta.Core;

public class SantaDbContext(DbContextOptions<SantaDbContext> options) : DbContext(options)
{
    public DbSet<Assignment> Assignments => Set<Assignment>();
    public DbSet<Gift> Gifts => Set<Gift>();
    public DbSet<Participant> Participants => Set<Participant>();
    public DbSet<Wishlist> Wishlists => Set<Wishlist>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Participant configuration
        modelBuilder.Entity<Participant>()
            .HasKey(p => p.Id);

        modelBuilder.Entity<Participant>()
            .HasMany(p => p.Wishlists)
            .WithOne(w => w.Participant)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Participant>()
            .HasMany(p => p.ToAssignments)
            .WithOne(a => a.Sender)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Participant>()
            .HasMany(p => p.FromAssignments)
            .WithOne(a => a.Recipient)
            .OnDelete(DeleteBehavior.Restrict);

        // Wishlist configuration
        modelBuilder.Entity<Wishlist>()
            .HasKey(w => w.Id);

        modelBuilder.Entity<Wishlist>()
            .HasMany(w => w.Gifts)
            .WithOne(g => g.Wishlist)
            .OnDelete(DeleteBehavior.Cascade);

        // Gift configuration
        modelBuilder.Entity<Gift>()
            .HasKey(g => g.Id);

        // Assignment configuration
        modelBuilder.Entity<Assignment>()
            .HasKey(a => a.Id);
    }
}
