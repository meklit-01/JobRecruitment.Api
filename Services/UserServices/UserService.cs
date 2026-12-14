using JobRecruitment.Api.Services.Interfaces;
using JobRecruitment.Models;
using JobRecruitment.Data;
using JobRecruitment.Api.DTOs.User;

namespace JobRecruitment.Api.Services.Implementations;

public class UserService : IUserService
{
    private readonly InMemoryDataStore _store;
    private readonly IPasswordHasherService _passwordHasher;

    public UserService(InMemoryDataStore store, IPasswordHasherService passwordHasher)
    {
        _store = store;
        _passwordHasher = passwordHasher;
    }

    //Create a new user
    public UserResponseDto CreateUser(CreateUserDto dto)
    {
        //Check whether the email already exists

        var emailExists = _store.Users.Any(u=> u.Email.Equals(dto.Email, StringComparison.OrdinalIgnoreCase));

        if (emailExists)
        {
            throw new InvalidOperationException("Email is already registered.");
        }
        
        var user = new Users
        {
            Id = _store.Users.Count == 0
                ? 1
                : _store.Users.Max(u => u.Id) + 1,

            FullName = dto.FullName,
            Email = dto.Email,
            PasswordHash = _passwordHasher.HashPassword(dto.Password),

            //Public registration always creates an Applicant
            Role = "Applicant",
            CreatedAt = DateTime.UtcNow

        };
        _store.Users.Add(user);
        return MapToResponseDto(user);
    }

    //Get all users
    public List<UserResponseDto> GetAllUsers()
    {
        return _store.Users
            .Select(MapToResponseDto)
            .ToList();
    }

    //Get a user by Id
    public UserResponseDto? GetUserById(int id)
    {
        var user = _store.Users.FirstOrDefault(u => u.Id == id);

        if(user is null)
            return null;
        return MapToResponseDto(user);
    }

    //Update an existing user
    public UserResponseDto? UpdateUser(int id, UpdateUserDto dto)
    {
        var user = _store.Users.FirstOrDefault(u => u.Id == id);

        if (user is null)
            return null;
        user.FullName = dto.FullName;
        user.Email = dto.Email;

        return MapToResponseDto( user);
    }
    //Delete a user
    public bool DeleteUser(int id)
    {
        var user = _store.Users.FirstOrDefault(u => u.Id == id);

        if (user is null)
            return false;

        _store.Users.Remove(user);

        return true;
    }

    //Convert user model into UserResponseDto
    private static UserResponseDto MapToResponseDto(Users user)
    {
        return new UserResponseDto(
            user.Id,
            user.FullName,
            user.Email,
            user.Role,
            user.CreatedAt
            );
    }
}