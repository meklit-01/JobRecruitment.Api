using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using JobRecruitment.Api.DTOs.ApplicantProfiles;
using JobRecruitment.Api.Services.Interfaces;


namespace JobRecruitment.Api.Contollers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize(Roles = "Applicant")]
public class ApplicantProfilesController : ControllerBase
{
    private readonly IApplicantProfileService _profileService;

    public ApplicantProfilesController(
        IApplicantProfileService profileService)
    {
        _profileService = profileService;
    }

    private int GetCurrentUserId()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        return int.Parse(userId!);
    }

    [HttpPost]
    public ActionResult<ApplicantProfileResponseDto> CreateProfile(
        CreateApplicantProfileDto dto)
    {
        try
        {
            var userId = GetCurrentUserId();

            var result = _profileService.CreateProfile(userId, dto);

            return CreatedAtAction(
               nameof(GetMyProfile),
               null,
                result
                   );
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpGet("me")]
    public ActionResult<ApplicantProfileResponseDto> GetMyProfile()
    {
        var userId = GetCurrentUserId();

        var result = _profileService.GetProfileByUserId(userId);

        if (result is null)
            return NotFound(new { message = "Profile not found." });

        return Ok(result);
    }

    [HttpPut("me")]
    public ActionResult<ApplicantProfileResponseDto> UpdateMyProfile(
        UpdateApplicantProfileDto dto)
    {
        var userId = GetCurrentUserId();

        var result = _profileService.UpdateProfile(userId, dto);

        if (result is null)
            return NotFound(new { message = "Profile not found." });

        return Ok(result);
    }

    [HttpDelete("me")]
    public IActionResult DeleteMyProfile()
    {
        var userId = GetCurrentUserId();

        var deleted = _profileService.DeleteProfile(userId);

        if (!deleted)
            return NotFound(new { message = "Profile not found." });

        return NoContent();
    }
}
