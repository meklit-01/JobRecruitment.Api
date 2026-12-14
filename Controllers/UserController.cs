using JobRecruitment.Api.DTOs.User;
using JobRecruitment.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace JobRecruitment.Api.Contollers;

[ApiController]
[Route("api/v1/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet]
    public ActionResult<List<UserResponseDto>> GetAllUser()
    {
        var users = _userService.GetAllUsers();
        return Ok(users);
    }
    [HttpGet("{id}")]
    public ActionResult<UserResponseDto> GetUserById(int id)
    {
        var user = _userService.GetUserById(id);

        if(user is null)
            return NotFound();

        return Ok(user);
    }

    [HttpPut("{id}")]
    public ActionResult<UserResponseDto> UpdateUser(int id, UpdateUserDto dto)
    {
        var updatedUser = _userService.UpdateUser(id, dto);

        if(updatedUser is null)
            return NotFound();

        return Ok(updatedUser);
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteUser(int id)
    {
        var deleted = _userService.DeleteUser(id);

        if(!deleted)
            return NotFound();

        return NoContent();
    }

    [HttpPost]
    public ActionResult<UserResponseDto> CreateUser(CreateUserDto dto)
    {
        try
        {
            var createdUser = _userService.CreateUser(dto);

            return CreatedAtAction(
                nameof(GetUserById),
                new { id = createdUser.Id },
                createdUser);
        }
        catch(InvalidOperationException ex)
        {
            return Conflict(new {massage = ex.Message});
        }
    }
}