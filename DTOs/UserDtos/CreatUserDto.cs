namespace JobRecruitment.Api.DTOs.User;


public record CreateUserDto(
    string FullName,
    string Email,
    string Password
    );