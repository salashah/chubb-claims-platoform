using Claims.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Claims.Infrastructure.Persistence;

public class ClaimsDbContext : DbContext
{
    public ClaimsDbContext(DbContextOptions<ClaimsDbContext> options)
        : base(options)
    {
    }

    public DbSet<Claim> Claims => Set<Claim>();
    public DbSet<Claimant> Claimants => Set<Claimant>();
    public DbSet<ClaimStatusHistory> ClaimStatusHistories =>  Set<ClaimStatusHistory>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Claim>(entity =>
        {
            entity.HasKey(c => c.Id);

            entity.HasIndex(c => c.ClaimNumber)
                .IsUnique();

            entity.Property(c => c.ClaimNumber)
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(c => c.PolicyNumber)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(c => c.Description)
                .HasMaxLength(2000)
                .IsRequired();

            entity.Property(c => c.CurrencyCode)
                .HasMaxLength(3)
                .IsRequired();

            entity.Property(c => c.EstimatedAmount)
                .HasPrecision(18, 2);

            entity.Property(c => c.ApprovedAmount)
                .HasPrecision(18, 2);

            entity.Property(c => c.ClaimType)
                .HasConversion<string>();

            entity.Property(c => c.Status)
                .HasConversion<string>();

            entity.HasOne(c => c.Claimant)
                .WithMany()
                .HasForeignKey(c => c.ClaimantId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasMany(c => c.StatusHistory)
                .WithOne()
                .HasForeignKey(h => h.ClaimId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Claimant>(entity =>
        {
            entity.HasKey(c => c.Id);

            entity.Property(c => c.FullName)
                .HasMaxLength(150)
                .IsRequired();

            entity.Property(c => c.Email)
                .HasMaxLength(254)
                .IsRequired();

            entity.Property(c => c.MarketCode)
                .HasMaxLength(2)
                .IsRequired();
        });

        modelBuilder.Entity<ClaimStatusHistory>(entity =>
        {
            entity.HasKey(h => h.Id);

            entity.Property(h => h.Id)
                .ValueGeneratedNever();

            entity.Property(h => h.NewStatus)
                .HasConversion<string>();

            entity.Property(h => h.PreviousStatus)
                .HasConversion<string>();

            entity.Property(h => h.Notes)
                .HasMaxLength(1000);
        });
    }
}
