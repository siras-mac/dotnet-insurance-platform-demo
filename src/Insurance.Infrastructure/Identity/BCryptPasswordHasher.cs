using Insurance.Application.Common.Interfaces;

namespace Insurance.Infrastructure.Identity;

/// <summary>Password hashing backed by BCrypt (adaptive, salted).</summary>
public class BCryptPasswordHasher : IPasswordHasher
{
    public string Hash(string password) => BCrypt.Net.BCrypt.HashPassword(password);

    public bool Verify(string password, string hash) => BCrypt.Net.BCrypt.Verify(password, hash);
}
