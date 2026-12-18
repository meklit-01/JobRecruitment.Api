using Microsoft.AspNetCore.Http;

namespace JobRecruitment.Api.DTOs.JonApplications;

public record UploadApplicationDocumentDto(
    IFormFile Cv
    );