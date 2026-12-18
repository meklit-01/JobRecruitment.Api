using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using JobRecruitment.Api.Services.Interfaces;
using JobRecruitment.Api.DTOs.JonApplications;

namespace JobRecruitment.Api.Contollers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public class JobApplicationsController : ControllerBase
{
    private readonly IJobApplicationService _jobApplicationService;

    public JobApplicationsController(
        IJobApplicationService jobApplicationService)
    {
        _jobApplicationService = jobApplicationService;
    }

    // 1. Apply for a job
    [HttpPost]
    [Authorize(Roles = "Applicant")]
    public ActionResult<JobApplicationResponseDto> ApplyForJob(
        CreateJobApplicationDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userId, out var applicantId))
        {
            return Unauthorized();
        }

        try
        {
            var result = _jobApplicationService.CreateApplication(
                applicantId, dto);

            return CreatedAtAction(
                nameof(GetApplicationById),
                new { id = result.Id },
                result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    // 2. Get my applications
    [HttpGet("my-applications")]
    [Authorize(Roles = "Applicant")]
    public ActionResult<List<JobApplicationResponseDto>> GetMyApplications()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userId, out var applicantId))
        {
            return Unauthorized();
        }

        var applications = _jobApplicationService
            .GetMyApplications(applicantId);

        return Ok(applications);
    }

    // 3. Get application by ID
    [HttpGet("{id:int}")]
    public ActionResult<JobApplicationResponseDto> GetApplicationById(int id)
    {
        var application = _jobApplicationService.GetApplicationById(id);

        if (application is null)
        {
            return NotFound(new { message = "Application not found." });
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var userRole = User.FindFirstValue(ClaimTypes.Role);

        if (!int.TryParse(userId, out var currentUserId))
        {
            return Unauthorized();
        }

        if (userRole == "Applicant" &&
            application.ApplicantId != currentUserId)
        {
            return Forbid();
        }

        if (userRole != "Applicant" &&
            userRole != "HR" &&
            userRole != "Admin")
        {
            return Forbid();
        }

        return Ok(application);
    }

    // 4. Update application status
    [HttpPut("{id:int}/status")]
    [Authorize(Roles = "HR,Admin")]
    public ActionResult<JobApplicationResponseDto> UpdateApplicationStatus(
        int id,
        UpdateJobApplicationStatusDto dto)
    {
        string[] allowedStatuses =
        {
            "Pending",
            "UnderReview",
            "Shortlisted",
            "Rejected",
            "Hired"
        };

        if (string.IsNullOrWhiteSpace(dto.Status))
        {
            return BadRequest(new { message = "Status is required." });
        }

        var normalizedStatus = allowedStatuses.FirstOrDefault(
            s => s.Equals(dto.Status, StringComparison.OrdinalIgnoreCase));

        if (normalizedStatus is null)
        {
            return BadRequest(new
            {
                message = "Invalid status. Allowed statuses: Pending, UnderReview, Shortlisted, Rejected, Hired."
            });
        }

        var result = _jobApplicationService.UpdateApplicationStatus(
            id,
            dto with { Status = normalizedStatus });

        if (result is null)
        {
            return NotFound(new { message = "Application not found." });
        }

        return Ok(result);
    }

    //5. Delete application
    [HttpDelete("{id:int}")]
    public IActionResult DeleteApplication(int id)
    {
        var application = _jobApplicationService.GetApplicationById(id);

        if(application is null)
        {
            return NotFound(new { message = "Application not found." });
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var userRole = User.FindFirstValue(ClaimTypes.Role);

        if(!int.TryParse(userId, out var currentUserId))
        {
            return Unauthorized();
        }
        if(userRole == "Applicant" &&
            application.ApplicantId != currentUserId)
        {
            return Forbid();
        }

        if(userRole != "Applicant" &&
            userRole != "HR" &&
            userRole != "Admin")
        {
            return Forbid();
        }

        var deleted = _jobApplicationService.DeleteApplication(id);

        if (!deleted)
        {
            return NotFound(new { message = "Application not found." });
        }

        return NoContent();
    }

    [HttpPost("{id:int}/upload-cv")]
    [Authorize(Roles = "Applicant")]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<JobApplicationResponseDto>> UploadCv(
        int id,
        [FromForm] UploadApplicationDocumentDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if(!int.TryParse(userId, out var applicantId))
        {
            return Unauthorized();
        }

        try
        {
            var result = await _jobApplicationService.UploadCvAsync(
                applicantId,
                id,
                dto.Cv);

            if(result is null)
            {
                return NotFound(new
                {
                    message = "Application not found."
                });
            }

            return Ok(result);
        }

        catch(InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

}
