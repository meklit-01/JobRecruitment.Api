using Microsoft.AspNetCore.Http;

namespace JobRecruitment.Api.Services.Interfaces;

public interface ICvStorageService
{
    Task<string> SaveCvAsync(IFormFile file);
}