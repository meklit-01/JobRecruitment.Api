namespace JobRecruitment.Api.DTOs.ApplicantProfiles;

public record UpdateApplicantProfileDto(
    string PhoneNumber,
    string Address,
    string Education,
    int YearOfGraduation,
    int YearOfExperience,
    string Skills
    );