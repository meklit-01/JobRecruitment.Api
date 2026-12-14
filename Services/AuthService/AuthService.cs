using JobRecruitment.Data;
using JobRecruitment.Api.DTOs.Auth;
using JobRecruitment.Api.Services.Interfaces;

namespace JobRecruitment.Api.Services.Implementations;

public class AuthService : IAuthService
{
    private readonly InMemoryDataStore _store;
    private readonly IPasswordHasherService _passwordHasher;
    private readonly ITokenService _tokenService;

    public AuthService(
        InMemoryDataStore store,
        IPasswordHasherService passwordHasher,
        ITokenService tokenService)
    {
        _store = store;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
    }

    public LoginResponseDto? Login(LoginDto dto)
    {
        //Find user by email
        var user = _store.Users.FirstOrDefault(
            u=> u.Email.Equals(dto.Email, StringComparison.OrdinalIgnoreCase)
            );

        //check whether user exists
        if(user is null)
            return null;

        //verify password
        var passwordIsValid = _passwordHasher.VerifyPassword(
            dto.Password,
            user.PasswordHash);

        if (!passwordIsValid)
            return null;
        var (token, expiresAt) = _tokenService.GenerateToken(
            user.Id,
            user.Email,
            user.Role);

        return new LoginResponseDto(token, expiresAt);
    }
}