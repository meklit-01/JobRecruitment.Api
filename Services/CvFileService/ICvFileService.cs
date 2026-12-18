using Microsoft.AspNetCore.Http;

namespace JobRecruitment.Api.Services.Interfaces;

public interface ICvFileService
{
    void ValidateCv(IFormFile file);
}