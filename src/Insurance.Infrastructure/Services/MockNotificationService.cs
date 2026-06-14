using Insurance.Application.Common.Interfaces;
using Microsoft.Extensions.Logging;

namespace Insurance.Infrastructure.Services;

/// <summary>
/// Writes notifications to a logged "outbox" instead of sending real email/SMS, so the
/// notification flow is observable in the container logs. Mirrors "Notification Services".
/// </summary>
public class MockNotificationService : INotificationService
{
    private readonly ILogger<MockNotificationService> _logger;

    public MockNotificationService(ILogger<MockNotificationService> logger) => _logger = logger;

    public Task SendAsync(string toEmail, string subject, string body, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "[Notification Outbox] To: {To} | Subject: {Subject}{NewLine}{Body}",
            toEmail, subject, Environment.NewLine, body);

        return Task.CompletedTask;
    }
}
