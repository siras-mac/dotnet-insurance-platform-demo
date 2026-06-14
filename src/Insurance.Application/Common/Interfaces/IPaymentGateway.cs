namespace Insurance.Application.Common.Interfaces;

public record PaymentChargeRequest(Guid PolicyId, decimal Amount, string Method);

public record PaymentChargeResult(bool Succeeded, string GatewayReference, string? FailureReason);

/// <summary>
/// Port for an external payment provider. The demo ships a mock implementation that
/// simulates gateway latency, a reference id and an occasional decline.
/// </summary>
public interface IPaymentGateway
{
    Task<PaymentChargeResult> ChargeAsync(PaymentChargeRequest request, CancellationToken cancellationToken = default);
}
