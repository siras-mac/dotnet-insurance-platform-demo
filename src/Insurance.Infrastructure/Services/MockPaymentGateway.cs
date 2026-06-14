using Insurance.Application.Common.Interfaces;
using Microsoft.Extensions.Logging;

namespace Insurance.Infrastructure.Services;

/// <summary>
/// Stand-in for a real payment provider. Simulates network latency, returns a
/// gateway reference, and declines implausible amounts to exercise the failure path.
/// Mirrors the "Payment Integration" inspiration without contacting any real service.
/// </summary>
public class MockPaymentGateway : IPaymentGateway
{
    private const decimal MockApprovalLimit = 10_000_000m;
    private readonly ILogger<MockPaymentGateway> _logger;

    public MockPaymentGateway(ILogger<MockPaymentGateway> logger) => _logger = logger;

    public async Task<PaymentChargeResult> ChargeAsync(PaymentChargeRequest request, CancellationToken cancellationToken = default)
    {
        await Task.Delay(150, cancellationToken); // simulate gateway round-trip

        var reference = $"MOCK-{Guid.NewGuid():N}"[..18].ToUpperInvariant();
        var succeeded = request.Amount > 0 && request.Amount <= MockApprovalLimit;

        _logger.LogInformation(
            "[MockPaymentGateway] Charge {Amount} via {Method} for policy {PolicyId} -> {Status} ({Reference})",
            request.Amount, request.Method, request.PolicyId, succeeded ? "APPROVED" : "DECLINED", reference);

        return new PaymentChargeResult(
            succeeded,
            reference,
            succeeded ? null : "Amount exceeds mock gateway approval limit.");
    }
}
