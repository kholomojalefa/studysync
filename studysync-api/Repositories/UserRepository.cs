using Microsoft.EntityFrameworkCore;
using StudySync.Data;
using StudySync.Interfaces;
using StudySync.Models;

namespace StudySync.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly StudySyncDbContext _context;

        public UserRepository(StudySyncDbContext context)
        {
            _context = context;
        }

        public List<User> GetAllUsers()
        {
            return _context.Users.ToList();
        }

        public User? GetUserById(int id)
        {
            return _context.Users.FirstOrDefault(u => u.Id == id);
        }

        public User? GetUserByEmail(string email)
        {
            return _context.Users.FirstOrDefault(u => u.Email == email);
        }

        public User CreateUser (User user)
        {
            _context.Users.Add(user);
            _context.SaveChanges();
            return user;
        }

        public bool UserExists(int id)
        {
            return _context.Users.Any(u => u.Id == id);
        }

        public bool EmailExists(string email)
        {
            return _context.Users.Any(e =>e.Email == email);
        }

    }

}
