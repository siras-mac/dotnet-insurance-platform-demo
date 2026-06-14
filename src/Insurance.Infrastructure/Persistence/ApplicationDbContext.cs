using Insurance.Application.Common.Interfaces;
using Insurance.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Insurance.Infrastructure.Persistence;

/// <summary>
/// EF Core persistence context. Implements <see cref="IApplicationDbContext"/> so the
/// Application layer depends on the abstraction, not this concrete type.
/// </summary>
public class ApplicationDbContext : DbContext, IApplicationDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Agent> Agents => Set<Agent>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Quote> Quotes => Set<Quote>();
    public DbSet<Policy> Policies => Set<Policy>();
    public DbSet<Payment> Payments => Set<Payment>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        // --- Money: explicit precision avoids silent truncation ---
        builder.Entity<Quote>().Property(x => x.CoverageAmount).HasPrecision(18, 2);
        builder.Entity<Quote>().Property(x => x.Premium).HasPrecision(18, 2);
        builder.Entity<Quote>().Property(x => x.RiskFactor).HasPrecision(5, 2);
        builder.Entity<Policy>().Property(x => x.CoverageAmount).HasPrecision(18, 2);
        builder.Entity<Policy>().Property(x => x.Premium).HasPrecision(18, 2);
        builder.Entity<Payment>().Property(x => x.Amount).HasPrecision(18, 2);

        // --- Enums stored as readable strings rather than ints ---
        builder.Entity<User>().Property(x => x.Role).HasConversion<string>().HasMaxLength(20);
        builder.Entity<Quote>().Property(x => x.ProductType).HasConversion<string>().HasMaxLength(20);
        builder.Entity<Quote>().Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
        builder.Entity<Policy>().Property(x => x.ProductType).HasConversion<string>().HasMaxLength(20);
        builder.Entity<Policy>().Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
        builder.Entity<Payment>().Property(x => x.Status).HasConversion<string>().HasMaxLength(20);

        // --- Required strings + lengths ---
        builder.Entity<User>().Property(x => x.Email).IsRequired().HasMaxLength(256);
        builder.Entity<Agent>().Property(x => x.Code).IsRequired().HasMaxLength(20);
        builder.Entity<Quote>().Property(x => x.QuoteNumber).IsRequired().HasMaxLength(40);
        builder.Entity<Policy>().Property(x => x.PolicyNumber).IsRequired().HasMaxLength(40);

        // --- Unique business keys ---
        builder.Entity<User>().HasIndex(x => x.Email).IsUnique();
        builder.Entity<Agent>().HasIndex(x => x.Code).IsUnique();
        builder.Entity<Quote>().HasIndex(x => x.QuoteNumber).IsUnique();
        builder.Entity<Policy>().HasIndex(x => x.PolicyNumber).IsUnique();

        // --- Relationships (delete behaviour kept conservative) ---
        builder.Entity<Customer>()
            .HasOne(c => c.Agent).WithMany(a => a.Customers)
            .HasForeignKey(c => c.AgentId).OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Quote>()
            .HasOne(q => q.Agent).WithMany(a => a.Quotes)
            .HasForeignKey(q => q.AgentId).OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Policy>()
            .HasOne(p => p.Agent).WithMany(a => a.Policies)
            .HasForeignKey(p => p.AgentId).OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Policy>()
            .HasMany(p => p.Payments).WithOne(pay => pay.Policy)
            .HasForeignKey(pay => pay.PolicyId).OnDelete(DeleteBehavior.Cascade);

        base.OnModelCreating(builder);
    }
}
