namespace JobRecruitment.Api.DTOs.Auth;

public record LoginResponseDto(
    string AccessToken,
    DateTime ExpireAt);