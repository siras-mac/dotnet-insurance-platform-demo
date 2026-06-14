using Insurance.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Insurance.Application.Common.Interfaces;

/// <summary>
/// Abstraction over the persistence context so the Application layer can query and
/// persist without referencing the concrete EF Core DbContext in Infrastructure.
/// </summary>
public interface IApplicationDbContext
{
    DbSet<User> Users { get; }
    DbSet<Agent> Agents { get; }
    DbSet<Customer> Customers { get; }
    DbSet<Quote> Quotes { get; }
    DbSet<Policy> Policies { get; }
    DbSet<Payment> Payments { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
