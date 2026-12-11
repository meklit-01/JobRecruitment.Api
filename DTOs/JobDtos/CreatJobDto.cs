namespace JobRecruitment.Api.DTOs.Jobs;

public record CreateJobDto(
    string Title,
    string Description,
    string Requirements,
    decimal Salary,
    string Location,
    DateTime Deadline
);