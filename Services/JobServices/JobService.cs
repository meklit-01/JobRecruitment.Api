using JobRecruitment.Api.Services.Interfaces;
using JobRecruitment.Api.DTOs.Jobs;
using JobRecruitment.Models;
using JobRecruitment.Data;

namespace JobRecruitment.Api.Services.Implementations;

public class JobService : IJobService
{
    private readonly InMemoryDataStore _store;

    public JobService(InMemoryDataStore store)
    {
        _store = store;
    }

    //Create a new job
    public JobResponseDto CreateJob(CreateJobDto dto)
    {
        var job= new Job
        {
            Id = _store.Jobs.Count == 0
                ? 1
                : _store.Jobs.Max(j => j.Id) + 1,
            Title = dto.Title,
            Description = dto.Description,
            Requirements = dto.Requirements,
            Salary = dto.Salary,
            Location = dto.Location,
            Deadline = dto.Deadline,

            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _store.Jobs.Add(job);
        //convert the Job model into a response DTO instead of returning the model directly.
        return MapToResponseDto(job);
    }

    //Get all jobs

    public List<JobResponseDto> GetAllJobs()
    {
        return _store.Jobs
            .Select(MapToResponseDto)
            .ToList();
    }

    //Get a job by Id

    public JobResponseDto? GetJobById(int id)
    {
        var job = _store.Jobs.FirstOrDefault(j => j.Id == id);

        if (job is null)
            return null;
        return MapToResponseDto(job);
    }

    //Update an exisiting job

    public JobResponseDto? UpdateJob(int id, UpdateJobDto dto)
    {
        var job = _store.Jobs.FirstOrDefault(j  => j.Id == id);

        if (job is null)
            return null;

        job.Title = dto.Title;
        job.Description = dto.Description;
        job.Requirements = dto.Requirements;
        job.Salary = dto.Salary;
        job.Location = dto.Location;
        job.Deadline = dto.Deadline;
        job.IsActive = dto.IsActive;

        return MapToResponseDto( job );
    }

    //Delete a Job
    public bool DeleteJob(int id)
    {
        var job = _store.Jobs.FirstOrDefault( j => j.Id == id);

        if(job is null)
            return false;

        _store.Jobs.Remove( job );

        return true;
    }

    //Convert job model into JobResponseDto

    private static JobResponseDto MapToResponseDto(Job job)
    {
        return new JobResponseDto(
            job.Id,
            job.Title,
            job.Description,
            job.Requirements,
            job.Salary,
            job.Location,
            job.Deadline,
            job.IsActive,
            job.CreatedAt);
    }
}