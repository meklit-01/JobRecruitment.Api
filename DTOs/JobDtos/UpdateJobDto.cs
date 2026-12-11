namespace JobRecruitment.Api.DTOs.Jobs;

public record UpdateJobDto(
    string Title,
    string Description,
    string Requirements,
    decimal Salary,
    string Location,
    DateTime Deadline,
    bool IsActive
    );