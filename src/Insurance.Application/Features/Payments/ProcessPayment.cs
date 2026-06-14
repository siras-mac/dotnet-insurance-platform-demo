using FluentValidation;
using Insurance.Application.Common.Exceptions;
using Insurance.Application.Common.Interfaces;
using Insurance.Domain.Entities;
using Insurance.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Insurance.Application.Features.Payments;

/// <summary>
/// Charges a policy's premium through the (mock) payment gateway. On success the
/// policy is activated and the customer is notified via the notification service.
/// This is the orchestration point that ties payment + notification together,
/// mirroring the "Payment Integration / Notification Services" inspiration.
/// </summary>
public record ProcessPaymentCommand(Guid PolicyId, string Method = "credit_card") : IRequest<PaymentDto>;

public class ProcessPaymentCommandValidator : AbstractValidator<ProcessPaymentCommand>
{
    private static readonly string[] AllowedMethods = { "credit_card", "promptpay", "bank_transfer" };

    public ProcessPaymentCommandValidator()
    {
        RuleFor(x => x.PolicyId).NotEmpty();
        RuleFor(x => x.Method)
            .Must(m => AllowedMethods.Contains(m))
            .WithMessage($"Method must be one of: {string.Join(", ", AllowedMethods)}.");
    }
}

public class ProcessPaymentCommandHandler : IRequestHandler<ProcessPaymentCommand, PaymentDto>
{
    private readonly IApplicationDbContext _db;
    private readonly IPaymentGateway _gateway;
    private readonly INotificationService _notifications;

    public ProcessPaymentCommandHandler(
        IApplicationDbContext db,
        IPaymentGateway gateway,
        INotificationService notifications)
    {
        _db = db;
        _gateway = gateway;
        _notifications = notifications;
    }

    public async Task<PaymentDto> Handle(ProcessPaymentCommand request, CancellationToken cancellationToken)
    {
        var policy = await _db.Policies
            .Include(p => p.Customer)
            .FirstOrDefaultAsync(p => p.Id == request.PolicyId, cancellationToken)
            ?? throw new NotFoundException(nameof(Policy), request.PolicyId);

        if (policy.Status != PolicyStatus.PendingPayment)
            throw new ConflictException("Policy is not awaiting payment.");

        var payment = new Payment
        {
            PolicyId = policy.Id,
            Amount = policy.Premium,
            Method = request.Method,
            Status = PaymentStatus.Pending
        };

        var result = await _gateway.ChargeAsync(
            new PaymentChargeRequest(policy.Id, policy.Premium, request.Method), cancellationToken);

        payment.GatewayReference = result.GatewayReference;
        payment.ProcessedAtUtc = DateTime.UtcNow;
        payment.Status = result.Succeeded ? PaymentStatus.Succeeded : PaymentStatus.Failed;

        if (result.Succeeded)
        {
            policy.Status = PolicyStatus.Active;
            policy.UpdatedAtUtc = DateTime.UtcNow;

            if (policy.Customer is not null)
            {
                await _notifications.SendAsync(
                    policy.Customer.Email,
                    subject: $"Policy {policy.PolicyNumber} is now active",
                    body: $"Dear {policy.Customer.FullName}, your payment of {policy.Premium:C} was received and " +
                          $"policy {policy.PolicyNumber} is active until {policy.EndDateUtc:yyyy-MM-dd}.",
                    cancellationToken);
            }
        }

        _db.Payments.Add(payment);
        await _db.SaveChangesAsync(cancellationToken);

        return PaymentDto.FromEntity(payment);
    }
}
