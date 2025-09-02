using Insurer.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Insurer.Infrastructure.Persistence;

public class InsurerDbContext : DbContext
{
    public InsurerDbContext(DbContextOptions<InsurerDbContext> options) : base(options)
    {
    }

    public DbSet<Policy> Policies => Set<Policy>();
    public DbSet<PolicyMember> PolicyMembers => Set<PolicyMember>();
    public DbSet<SubmittedClaim> SubmittedClaims => Set<SubmittedClaim>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Policy>(b =>
        {
            b.HasKey(x => x.Id);
            b.Property(x => x.Name).IsRequired().HasMaxLength(200);
            b.Property(x => x.Description).HasMaxLength(1000);
            b.Property(x => x.CreationDate).IsRequired();
            b.Property(x => x.EffectiveDate).IsRequired();
            b.Property(x => x.ExpiryDate).IsRequired();
            b.Property(x => x.PolicyType).IsRequired();
            b.HasMany(x => x.Members)
                .WithOne(x => x.Policy!)
                .HasForeignKey(x => x.PolicyId)
                .OnDelete(DeleteBehavior.Cascade);
            b.HasMany(x => x.Claims)
                .WithOne(x => x.Policy!)
                .HasForeignKey(x => x.PolicyId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<PolicyMember>(b =>
        {
            b.HasKey(x => x.Id);
            b.Property(x => x.FullName).IsRequired().HasMaxLength(200);
            b.Property(x => x.CreatedAt).IsRequired();
        });

        modelBuilder.Entity<SubmittedClaim>(b =>
        {
            b.HasKey(x => x.Id);
            b.Property(x => x.Amount).HasColumnType("decimal(18,2)");
            b.Property(x => x.CreatedAt).IsRequired();
            b.HasOne(x => x.PolicyMember)
                .WithMany()
                .HasForeignKey(x => x.PolicyMemberId)
                .OnDelete(DeleteBehavior.NoAction);
        });
    }
}
