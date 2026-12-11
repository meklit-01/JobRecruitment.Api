namespace JobRecruitment.Api.DTOs.User;

public record ChangePasswordDto(
    string CurrentPassword,
    string NewPassword
    );