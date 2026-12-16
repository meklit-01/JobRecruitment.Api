namespace JobRecruitment.Models;


public class ApplicantProfile
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string PhoneNumber { get; set; } = string.Empty;
    public string Address { get; set; }= string.Empty;
    public string Education {  get; set; } = string.Empty;
    public int YearOfGraduation { get; set; }
    public int YearOfExperience { get; set; }
    public string Skills {  get; set; } = string.Empty;
}