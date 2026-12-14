using JobRecruitment.Api.DTOs.Auth;

namespace JobRecruitment.Api.Services.Interfaces;

public interface IAuthService
{
    LoginResponseDto? Login(LoginDto dto);
}

