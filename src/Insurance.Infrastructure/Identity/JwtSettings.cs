namespace Insurance.Infrastructure.Identity;

/// <summary>Strongly-typed JWT configuration bound from the "Jwt" config section.</summary>
public class JwtSettings
{
    public string Issuer { get; set; } = "insurance-platform-demo";
    public string Audience { get; set; } = "insurance-platform-demo-clients";

    /// <summary>HMAC signing key. In production this must come from a secret store, not source control.</summary>
    public string Key { get; set; } = string.Empty;

    public int ExpiryMinutes { get; set; } = 60;
}
