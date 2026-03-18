using StudySync.Models;

namespace StudySync.Interfaces
{
    public interface IUserRepository
    {
        List<User> GetAllUsers();
        User? GetUserById(int id);
        User? GetUserByEmail(string email);
        User CreateUser(User user);
        bool UserExists(int id);
        bool EmailExists(string email);
    }
}
