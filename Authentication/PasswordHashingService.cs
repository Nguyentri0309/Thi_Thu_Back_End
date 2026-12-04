using Microsoft.AspNetCore.Identity;

namespace GAM106.Authentication;

public class PasswordHashingService
{
    public const string DefaultPassword = "Abc@123";

    private readonly PasswordHasher<object> _hasher = new();
    private readonly object _user = new();

    public string HashPassword(string password) => _hasher.HashPassword(_user, password);

    public bool VerifyPassword(string hashedPassword, string password) =>
        _hasher.VerifyHashedPassword(_user, hashedPassword, password) != PasswordVerificationResult.Failed;
}
