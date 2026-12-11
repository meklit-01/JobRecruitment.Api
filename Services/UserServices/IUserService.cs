using JobRecruitment.Api.DTOs.Jobs;
using JobRecruitment.Api.DTOs.User;


namespace JobRecruitment.Api.Services.Interfaces;

public interface IUserService
{
    UserResponseDto CreateUser(CreateUserDto dto);
    List<UserResponseDto> GetAllUsers();
    UserResponseDto? GetUserById(int id);
    UserResponseDto? UpdateUser(int id, UpdateUserDto dto);
    bool DeleteUser(int id);
}