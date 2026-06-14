namespace Insurance.Domain.Enums;

/// <summary>Application roles used for JWT role-based access control.</summary>
public enum UserRole
{
    Admin = 1,
    Agent = 2
}

/// <summary>The insurance product lines supported by the demo platform.</summary>
public enum InsuranceProductType
{
    Motor = 1,
    Health = 2,
    Travel = 3,
    Property = 4
}

/// <summary>Lifecycle of a quote, from draft to a binding offer.</summary>
public enum QuoteStatus
{
    Draft = 1,
    Quoted = 2,
    Accepted = 3,
    Expired = 4
}

/// <summary>Lifecycle of an issued policy.</summary>
public enum PolicyStatus
{
    PendingPayment = 1,
    Active = 2,
    Lapsed = 3,
    Cancelled = 4
}

/// <summary>Result of a payment attempt against the (mock) gateway.</summary>
public enum PaymentStatus
{
    Pending = 1,
    Succeeded = 2,
    Failed = 3
}
