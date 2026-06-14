using FluentAssertions;
using Insurance.Application.Common.Exceptions;
using Insurance.Application.Features.Quotes;
using Insurance.Domain.Entities;
using Insurance.Domain.Enums;
using Insurance.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Insurance.Application.Tests.Quotes;

public class CreateQuoteCommandHandlerTests
{
    private static ApplicationDbContext NewInMemoryDb()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        return new ApplicationDbContext(options);
    }

    [Fact]
    public async Task Handle_CreatesQuote_WithCalculatedPremiumAndDerivedAgent()
    {
        await using var db = NewInMemoryDb();
        var agent = new Agent { Code = "AG-001", FullName = "Test Agent", Email = "a@demo.local", Phone = "0" };
        var customer = new Customer { FullName = "Test Customer", Email = "c@example.com", Phone = "0", Agent = agent };
        db.Agents.Add(agent);
        db.Customers.Add(customer);
        await db.SaveChangesAsync();

        var handler = new CreateQuoteCommandHandler(db);
        var command = new CreateQuoteCommand(customer.Id, InsuranceProductType.Motor, 500_000m, 12, 1.2m);

        var dto = await handler.Handle(command, CancellationToken.None);

        dto.Premium.Should().Be(32_400.00m);
        dto.AgentId.Should().Be(agent.Id); // agent derived from the customer
        dto.QuoteNumber.Should().StartWith("QT-");
        (await db.Quotes.CountAsync()).Should().Be(1);
    }

    [Fact]
    public async Task Handle_UnknownCustomer_ThrowsNotFound()
    {
        await using var db = NewInMemoryDb();
        var handler = new CreateQuoteCommandHandler(db);
        var command = new CreateQuoteCommand(Guid.NewGuid(), InsuranceProductType.Health, 100_000m, 6, 1.0m);

        var act = () => handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }
}
