namespace JobRecruitment.Api.Services.Interfaces;


public interface ITokenService
{
    (string Token, DateTime ExpiresAt) GenerateToken(
        int userId,
        string email,
        string role
        );
}