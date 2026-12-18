using Microsoft.AspNetCore.Http;
using JobRecruitment.Api.Services.Interfaces;



namespace JobRecruitment.Api.Services.Implementations;

public class CvStorageService : ICvStorageService
{
    private readonly string _cvForlder;

    public CvStorageService(IWebHostEnvironment environment)
    {
        //store cvs outsid the publicly accessible wwwrot folder.
        _cvForlder = Path.Combine(
            environment.ContentRootPath,
            "PrivateStorage",
            "CVs");
    }

    public async Task<string> SaveCvAsync(IFormFile file)
    {
        //create the foler if it does not exist.
        Directory.CreateDirectory(_cvForlder);
        

        //Genetate unique filename.
        var fileName = $"{Guid.NewGuid():N}.pdf";

        var filePath = Path.Combine(_cvForlder, fileName);

        //save the uploaded file asynchronously.
        await using (var stream =new FileStream(
            filePath,
            FileMode.CreateNew,
            FileAccess.Write))
        {
            await file.CopyToAsync(stream);
        }
        //return only the genetated filename

        return fileName;
    }
}