namespace Insurance.Application.Common.Interfaces;

/// <summary>
/// Port for outbound customer notifications (email / SMS). The mock implementation
/// writes to a logged "outbox" so the flow is observable without a real provider.
/// </summary>
public interface INotificationService
{
    Task SendAsync(string toEmail, string subject, string body, CancellationToken cancellationToken = default);
}
