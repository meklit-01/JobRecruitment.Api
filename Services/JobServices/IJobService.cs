using JobRecruitment.Api.DTOs.Jobs;

namespace JobRecruitment.Api.Services.Interfaces;

public interface IJobService
{
    JobResponseDto CreateJob(CreateJobDto dto);
    List<JobResponseDto> GetAllJobs();
    JobResponseDto? GetJobById(int id);
    JobResponseDto? UpdateJob(int id, UpdateJobDto dto);
    bool DeleteJob(int id);
}