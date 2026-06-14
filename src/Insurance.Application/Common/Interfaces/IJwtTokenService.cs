using Insurance.Domain.Entities;

namespace Insurance.Application.Common.Interfaces;

public record AccessToken(string Token, DateTime ExpiresAtUtc);

/// <summary>Port for issuing signed JWT access tokens for an authenticated user.</summary>
public interface IJwtTokenService
{
    AccessToken Generate(User user);
}
