namespace JobRecruitment.Api.DTOs.Jobs;

public record JobResponseDto(
    int Id,
    string Title,
    string Description,
    string Requirements,
    decimal? Salary,
    string Location,
    DateTime Deadline,
    bool IsActive,
    DateTime CreateAt
    
    );