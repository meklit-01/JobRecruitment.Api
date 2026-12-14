using Microsoft.AspNetCore.Mvc;
using JobRecruitment.Api.Services.Interfaces;
using JobRecruitment.Api.DTOs.Auth;



namespace JobRecruitment.Api.Contollers;

[ApiController]
[Route("api/v1/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    public ActionResult<LoginResponseDto> Login(LoginDto dto)
    {
        var result = _authService.Login(dto);


        if (result is null)
            return Unauthorized(new
            {
                message = "Invalid email ot password."
            });
        return Ok(result);
    }
}