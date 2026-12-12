using JobRecruitment.Api.Services.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace JobRecruitment.Api.Services.Implementations;

public class PasswordHasherService : IPasswordHasherService
{
    private readonly PasswordHasher<object> _passwordHasher;

    public PasswordHasherService()
    {
        _passwordHasher = new PasswordHasher<object>();
    }

    public string HashPassword(string password)
    {
        return _passwordHasher.HashPassword(null, password);
    }

    public bool VerifyPassword(string password, string passwordHash)
    {
        var result = _passwordHasher.VerifyHashedPassword(null, passwordHash, password);

        return result != PasswordVerificationResult.Failed;
    }
}