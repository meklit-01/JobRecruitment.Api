using JobRecruitment.Models;

namespace JobRecruitment.Data;

public class InMemoryDataStore
{
    public List<Job> Jobs { get; } = new();
    public List<Users> Users { get; } = new();
    public List<ApplicantProfile> ApplicantProfiles { get; } = new();
    public List<JobApplication> JobApplications { get; } = new();
}