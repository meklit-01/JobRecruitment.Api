using JobRecruitment.Api.DTOs.ApplicantProfiles;

namespace JobRecruitment.Api.Services.Interfaces;

public interface IApplicantProfileService
{
    ApplicantProfileResponseDto CreateProfile(int userId, CreateApplicantProfileDto dto);
    ApplicantProfileResponseDto? GetProfileByUserId(int userId);
    ApplicantProfileResponseDto? UpdateProfile(int userId, UpdateApplicantProfileDto dto);
    bool DeleteProfile(int userId);
}
