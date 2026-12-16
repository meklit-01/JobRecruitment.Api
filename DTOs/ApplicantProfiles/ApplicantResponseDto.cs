namespace JobRecruitment.Api.DTOs.ApplicantProfiles;

public record ApplicantProfileResponseDto(
    int Id,
    int UserId,
    string PhoneNumber,
    string Address,
    string Education,
    int YearOfGraduation,
    int YearOfExperience,
    string Skills
    );