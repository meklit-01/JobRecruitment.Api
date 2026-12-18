namespace JobRecruitment.Models;

public class JobApplication
{
    public int Id { get; set; }

    public int ApplicantId { get; set; }

    public int JobId { get; set; }

    public DateTime AppliedAt { get; set; }

    public string Status { get; set; } = "Pending";

    public string? CoverLetterPath { get; set; }

    public string? CvPath { get; set; }
}