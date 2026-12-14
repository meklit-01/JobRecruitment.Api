using Microsoft.AspNetCore.Mvc;
using JobRecruitment.Api.Services.Implementations;
using JobRecruitment.Api.Services.Interfaces;
using JobRecruitment.Api.DTOs.Jobs;
using Microsoft.AspNetCore.Authorization;

namespace JobRecruitment.Api.Contollers;

[ApiController]
[Route("api/v1/[controller]")]

public class JobController : ControllerBase
{
    private readonly IJobService _jobService;

    public JobController(IJobService jobService)
    {
        _jobService = jobService;
    }

    [HttpGet]
    public ActionResult<List<JobResponseDto>> GetAllJons()
    {
        var jobs = _jobService.GetAllJobs();
        return Ok(jobs);
    }

    [HttpGet("{id}")]
    public ActionResult<JobResponseDto> GetJobById(int id)
    {
        var job = _jobService.GetJobById(id);

        if (job is null)
            return NotFound();
        return Ok(job);
    }
    [Authorize(Roles = "HR,Admin")]
    [HttpPost]
    public ActionResult<JobResponseDto> CreateJob(CreateJobDto dto)
    {
        var createdJob = _jobService.CreateJob(dto);

        return CreatedAtAction(
            nameof(GetJobById),
            new { id = createdJob.Id },
            createdJob
            );
    }
    [Authorize(Roles = "HR,Admin")]
    [HttpPut("{id}")]

    public ActionResult<JobResponseDto> UpdateJob(
        int id,
        UpdateJobDto dto)
    {
        var updateJob = _jobService.UpdateJob(id, dto);

        if (updateJob is null)
            return NotFound();

        return Ok(updateJob);
    }
    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public IActionResult DeleteJob(int id)
    {
        var deleted = _jobService.DeleteJob(id);

        if (!deleted)
            return NotFound();

        return NoContent();
    }
}