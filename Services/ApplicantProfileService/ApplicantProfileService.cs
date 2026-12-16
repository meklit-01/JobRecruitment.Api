using JobRecruitment.Api.Services.Interfaces;
using JobRecruitment.Data;
using JobRecruitment.Models;
using JobRecruitment.Api.DTOs.ApplicantProfiles;

namespace JobRecruitment.Api.Services.Implementations;

public class ApplicantProfileService : IApplicantProfileService
{
    private readonly InMemoryDataStore _store;

    public ApplicantProfileService(InMemoryDataStore store)
    {
        _store = store;
    }

    public ApplicantProfileResponseDto CreateProfile(int userId, CreateApplicantProfileDto dto)
    {
        // Check whether this user already has a profile.
        var existingProfile = _store.ApplicantProfiles
            .FirstOrDefault(p => p.UserId == userId);

        if (existingProfile is not null)
        {
            throw new InvalidOperationException(
                "This applicant already has a profile.");
        }

        // Generate a new profile ID.
        var newId = _store.ApplicantProfiles.Count == 0
            ? 1
            : _store.ApplicantProfiles.Max(p => p.Id) + 1;

        var profile = new ApplicantProfile
        {
            Id = newId,
            UserId = userId,
            PhoneNumber = dto.PhoneNumber,
            Address = dto.Address,
            Education = dto.Education,
            YearOfGraduation = dto.YearOfGraduation,
            YearOfExperience = dto.YearOfExperience,
            Skills = dto.Skills
        };

        _store.ApplicantProfiles.Add(profile);

        return MapToResponse(profile);
    }

    public ApplicantProfileResponseDto? GetProfileByUserId(int userId)
    {
        var profile = _store.ApplicantProfiles
            .FirstOrDefault(p => p.UserId == userId);

        return profile is null ? null : MapToResponse(profile);
    }

    public ApplicantProfileResponseDto? UpdateProfile(
        int userId,
        UpdateApplicantProfileDto dto)
    {
        var profile = _store.ApplicantProfiles
            .FirstOrDefault(p => p.UserId == userId);

        if (profile is null)
            return null;

        profile.PhoneNumber = dto.PhoneNumber;
        profile.Address = dto.Address;
        profile.Education = dto.Education;
        profile.YearOfGraduation = dto.YearOfGraduation;
        profile.YearOfExperience = dto.YearOfExperience;
        profile.Skills = dto.Skills;

        return MapToResponse(profile);
    }

    public bool DeleteProfile(int userId)
    {
        var profile = _store.ApplicantProfiles
            .FirstOrDefault(p => p.UserId == userId);

        if (profile is null)
            return false;

        _store.ApplicantProfiles.Remove(profile);

        return true;
    }

    private static ApplicantProfileResponseDto MapToResponse(
        ApplicantProfile profile)
    {
        return new ApplicantProfileResponseDto(
            profile.Id,
            profile.UserId,
            profile.PhoneNumber,
            profile.Address,
            profile.Education,
            profile.YearOfGraduation,
            profile.YearOfExperience,
            profile.Skills
        );
    }
}
