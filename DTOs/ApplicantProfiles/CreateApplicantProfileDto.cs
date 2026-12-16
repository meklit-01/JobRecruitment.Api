namespace JobRecruitment.Api.DTOs.ApplicantProfiles;

public record CreateApplicantProfileDto(
    string PhoneNumber,
    string Address,
    string Education,
    int YearOfGraduation,
    int YearOfExperience,
    string Skills
    );