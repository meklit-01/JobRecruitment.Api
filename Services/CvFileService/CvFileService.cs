
using Microsoft.AspNetCore.Http;
using JobRecruitment.Api.Services.Interfaces;

namespace JobRecruitment.Api.Services.Implementations;

public class CvFileService : ICvFileService
{
    private const long MaxFileSize = 5 * 1024 * 1024;

    public void ValidateCv(IFormFile file)
    {
        // 1. Check whether a file was provided.
        if (file is null || file.Length == 0)
        {
            throw new InvalidOperationException(
                "Please upload a CV.");
        }

        // 2. Check file size.
        if (file.Length > MaxFileSize)
        {
            throw new InvalidOperationException(
                "CV size must not exceed 5 MB.");
        }

        // 3. Check file extension.
        var extension = Path.GetExtension(file.FileName);

        if (!extension.Equals(
            ".pdf",
            StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "Only PDF files are allowed.");
        }

        // 4. Check the actual PDF file signature.
        using var stream = file.OpenReadStream();

        var signature = new byte[5];
        var bytesRead = stream.Read(signature, 0, signature.Length);

        if (bytesRead != 5 ||
            signature[0] != 0x25 ||
            signature[1] != 0x50 ||
            signature[2] != 0x44 ||
            signature[3] != 0x46 ||
            signature[4] != 0x2D)
        {
            throw new InvalidOperationException(
                "The uploaded file is not a valid PDF.");
        }
    }
}
