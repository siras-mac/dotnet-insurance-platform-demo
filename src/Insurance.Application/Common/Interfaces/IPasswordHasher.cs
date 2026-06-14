namespace Insurance.Application.Common.Interfaces;

/// <summary>Port for password hashing/verification (BCrypt in Infrastructure).</summary>
public interface IPasswordHasher
{
    string Hash(string password);
    bool Verify(string password, string hash);
}
