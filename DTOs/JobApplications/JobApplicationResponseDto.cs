namespace JobRecruitment.Api.DTOs.JonApplications;

public record JobApplicationResponseDto(
    int Id,
    int ApplicantId,
    int JobId,
    DateTime AppliedAt,
    string Status,
    string? CoverLetterPath,
    string? CvPath
);