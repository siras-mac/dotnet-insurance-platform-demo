using Insurance.Application.Common.Interfaces;
using Insurance.Domain.Entities;
using Insurance.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Insurance.Infrastructure.Persistence;

/// <summary>
/// Idempotent seed data so the API has agents, customers and login accounts
/// to demonstrate the quote → policy → payment flow on first run.
/// </summary>
public static class ApplicationDbContextSeed
{
    public static async Task SeedAsync(ApplicationDbContext db, IPasswordHasher hasher)
    {
        if (await db.Agents.AnyAsync())
            return; // already seeded

        var agentA = new Agent { Code = "AG-001", FullName = "Somchai Wattana", Email = "somchai@demo.local", Phone = "081-000-0001" };
        var agentB = new Agent { Code = "AG-002", FullName = "Nicha Phromchai", Email = "nicha@demo.local", Phone = "081-000-0002" };
        db.Agents.AddRange(agentA, agentB);

        var customers = new[]
        {
            new Customer { FullName = "Anan Srisuk",   NationalId = "1100100100101", Email = "anan@example.com",  Phone = "082-100-0001", DateOfBirth = new DateOnly(1990, 5, 12), Agent = agentA },
            new Customer { FullName = "Ploy Kittikun",  NationalId = "1100100100102", Email = "ploy@example.com",  Phone = "082-100-0002", DateOfBirth = new DateOnly(1985, 11, 3), Agent = agentA },
            new Customer { FullName = "Krit Mongkol",   NationalId = "1100100100103", Email = "krit@example.com",  Phone = "082-100-0003", DateOfBirth = new DateOnly(1995, 1, 27), Agent = agentB },
        };
        db.Customers.AddRange(customers);

        // Demo logins. Passwords are hashed with BCrypt; never store plaintext.
        db.Users.AddRange(
            new User
            {
                Email = "admin@demo.local",
                FullName = "Platform Admin",
                PasswordHash = hasher.Hash("Admin@123"),
                Role = UserRole.Admin
            },
            new User
            {
                Email = "agent@demo.local",
                FullName = agentA.FullName,
                PasswordHash = hasher.Hash("Agent@123"),
                Role = UserRole.Agent,
                Agent = agentA
            });

        await db.SaveChangesAsync();
    }
}
