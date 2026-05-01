using HealthClaim360.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HealthClaim360.Infrastructure.Persistence;

public class ClaimDbContext : DbContext
{
    public ClaimDbContext(DbContextOptions<ClaimDbContext> options) : base(options) { }

    public DbSet<Claim> Claims => Set<Claim>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Claim>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.ClaimNumber).IsRequired().HasMaxLength(50);
            entity.HasIndex(e => e.ClaimNumber).IsUnique();
            entity.Property(e => e.MemberId).IsRequired().HasMaxLength(50);
            entity.Property(e => e.ProviderId).IsRequired().HasMaxLength(50);
            entity.Property(e => e.DiagnosisCode).IsRequired().HasMaxLength(20);
            entity.Property(e => e.ProcedureCode).IsRequired().HasMaxLength(20);
            entity.Property(e => e.ClaimAmount).HasPrecision(18, 2);
            entity.Property(e => e.ApprovedAmount).HasPrecision(18, 2);
            entity.Property(e => e.Status).HasConversion<string>();
            entity.Property(e => e.RejectionReason).HasMaxLength(500);
            entity.Property(e => e.CreatedBy).HasMaxLength(100);
        });

        // Seed data
        modelBuilder.Entity<Claim>().HasData(
            new Claim
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                ClaimNumber = "CLM-20250101-DEMO0001",
                MemberId = "MEM-001",
                ProviderId = "PRV-001",
                DiagnosisCode = "J06.9",
                ProcedureCode = "99213",
                ClaimAmount = 250.00m,
                ApprovedAmount = 200.00m,
                Status = Domain.Enums.ClaimStatus.Approved,
                ServiceDate = new DateTime(2025, 1, 1),
                SubmittedDate = new DateTime(2025, 1, 2),
                ProcessedDate = new DateTime(2025, 1, 5),
                CreatedBy = "system",
                CreatedAt = new DateTime(2025, 1, 2),
                UpdatedAt = new DateTime(2025, 1, 5)
            },
            new Claim
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                ClaimNumber = "CLM-20250115-DEMO0002",
                MemberId = "MEM-002",
                ProviderId = "PRV-002",
                DiagnosisCode = "M54.5",
                ProcedureCode = "97110",
                ClaimAmount = 450.00m,
                Status = Domain.Enums.ClaimStatus.UnderReview,
                ServiceDate = new DateTime(2025, 1, 15),
                SubmittedDate = new DateTime(2025, 1, 16),
                CreatedBy = "system",
                CreatedAt = new DateTime(2025, 1, 16),
                UpdatedAt = new DateTime(2025, 1, 16)
            }
        );
    }
}
