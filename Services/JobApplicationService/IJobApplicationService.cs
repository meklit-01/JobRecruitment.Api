using JobRecruitment.Api.DTOs.JonApplications;
using Microsoft.AspNetCore.Http;

namespace JobRecruitment.Api.Services.Interfaces;

public interface IJobApplicationService
{
    JobApplicationResponseDto CreateApplication(
        int applicatId,
        CreateJobApplicationDto dto);
    List<JobApplicationResponseDto> GetMyApplications(int applicatId);
    JobApplicationResponseDto? GetApplicationById(int id);
    JobApplicationResponseDto? UpdateApplicationStatus(
        int id,
        UpdateJobApplicationStatusDto dto);
    bool DeleteApplication(int id);
    Task<JobApplicationResponseDto?> UploadCvAsync(
        int applicantId,
        int applicationId,
        IFormFile cv);

}
