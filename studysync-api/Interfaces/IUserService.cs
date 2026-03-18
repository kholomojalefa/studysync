using StudySync.DTOs;
using StudySync.Models;

namespace StudySync.Interfaces
{
    public interface IUserService
    {
        List<UserResponseDto> GetAllUsers();
        UserResponseDto? GetUserById(int id);
        UserResponseDto? CreateUser(CreateUserDto dto);
        AuthResponseDto? Login(LoginDto dto);
    }
}
