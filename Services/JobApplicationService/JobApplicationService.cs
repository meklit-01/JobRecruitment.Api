using JobRecruitment.Api.DTOs.JonApplications;
using JobRecruitment.Api.Services.Interfaces;
using JobRecruitment.Data;
using JobRecruitment.Models;
using Microsoft.AspNetCore.Http;


namespace JobRecruitment.Api.Services.Implementations;

public class JobApplicationService : IJobApplicationService
{
    private readonly InMemoryDataStore _store;
    private readonly ICvFileService _cvFileService;
    private readonly ICvStorageService _cvStorageService;

    public JobApplicationService(InMemoryDataStore store,
        ICvFileService cvFileService,
        ICvStorageService cvStorageService)
    {
        _store = store;
        _cvFileService = cvFileService;
        _cvStorageService = cvStorageService;
    }

    public JobApplicationResponseDto CreateApplication(
        int applicantId,
        CreateJobApplicationDto dto)
    {
        //Check whether tha applicant exists.
        var applicant = _store.Users
            .FirstOrDefault(u  => u.Id == applicantId);

        if(applicant is null || applicant.Role != "Applicant")
        {
            throw new InvalidOperationException("Applicant not found.");
        }
        
        //check whether the job exist.
        var job = _store.Jobs
            .FirstOrDefault(j=>  j.Id == dto.JobId);

        if(job is null)
        {
            throw new KeyNotFoundException("job not found.");
        }

        //check whether the job is active.
        if (!job.IsActive)
        {
            throw new InvalidOperationException("This job is no longer accepting applications.");
        }

        //Prevent duplicate applications.
        var alreadyApplied = _store.JobApplications.Any(a =>
            a.ApplicantId == applicantId && 
            a.JobId == dto.JobId);

        if (alreadyApplied)
        {
            throw new InvalidOperationException("You already applied for this job.");
        }

        // Generate a new application ID.
        var newId = _store.JobApplications.Count == 0
            ?1
            : _store.JobApplications.Max(a => a.Id) + 1;

        //Create the application.
        var application = new JobApplication
        {
            Id = newId,
            ApplicantId = applicantId,
            JobId = dto.JobId,
            AppliedAt = DateTime.UtcNow,
            Status = "Pending"

        };

        // save in shered storage.
        _store.JobApplications.Add(application);

        return MapToResponse(application);


    }

    public List<JobApplicationResponseDto> GetMyApplications(int applicantId)
    {
        return _store.JobApplications
            .Where(a => a.ApplicantId == applicantId)
            .Select(MapToResponse) .ToList();
    }

    public JobApplicationResponseDto? GetApplicationById(int id)
    {
        var application = _store.JobApplications
            .FirstOrDefault(a => a.Id == id);

        if(application is null)
        {
            return null;
        }

        return MapToResponse(application);
    }

    public JobApplicationResponseDto? UpdateApplicationStatus(
        int id,
        UpdateJobApplicationStatusDto dto)
    {
        var application = _store.JobApplications
            .FirstOrDefault(a => a.Id == id);

        if (application is null)
        {
            return null;
        }

        application.Status = dto.Status;
        return MapToResponse(application);
            
    }

    public bool DeleteApplication(int id)
    {
        var application = _store.JobApplications
            .FirstOrDefault(a => a.Id == id);

        if(application is null)
        {
            return false;
        }

        _store.JobApplications.Remove(application);

        return true;
    }

    public async Task<JobApplicationResponseDto?> UploadCvAsync(
        int applicantId,
        int applicationId,
        IFormFile cv)
    {
        //find the application.
        var application = _store.JobApplications
            .FirstOrDefault(a => a.Id == applicantId &&
            a.ApplicantId == applicantId);

        if(application is null )
        {
            return null;
        }

        //validate the cv
        _cvFileService.ValidateCv(cv);
        //save the cv
        var fileName = await _cvStorageService.SaveCvAsync(cv);
        //update the application with the CV filename
        application.CvPath = fileName;
        //return the updated application
        return MapToResponse(application);
    }
    private static JobApplicationResponseDto MapToResponse(
        JobApplication application)
    {
        return new JobApplicationResponseDto(
            application.Id,
            application.ApplicantId,
            application.JobId,
            application.AppliedAt,
            application.Status,
            application.CoverLetterPath,
            application.CvPath);
    }

}