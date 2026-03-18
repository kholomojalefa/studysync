using StudySync.DTOs;
using StudySync.Interfaces;
using StudySync.Models;

namespace StudySync.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly TokenService _tokenService;
        
        public UserService(IUserRepository userRepository, TokenService tokenService)
        {
            _userRepository = userRepository;
            _tokenService = tokenService;
        }

        public List<UserResponseDto> GetAllUsers()
        {
            return _userRepository.GetAllUsers()
                .Select(u => MapToDto(u))
                .ToList();
        }

        public UserResponseDto? GetUserById(int id)
        {
            var user = _userRepository.GetUserById(id);
            
            if (user == null)
                return null;

            return MapToDto(user);
        }

        public UserResponseDto CreateUser(CreateUserDto dto)
        {
            //basic password hashing
            var user = new User 
            { 
                Name = dto.Name,
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password)
            };

            var created = _userRepository.CreateUser(user);

            return MapToDto(created);
        }

        public AuthResponseDto? Login(LoginDto dto)
        {
            //step 1 - find user by email
            var user = _userRepository.GetUserByEmail(dto.Email);
            if(user == null) return null;

            //step 2 - verify password
            var passwordValid = BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash);
            if (!passwordValid) return null;

            //step 3 - generate token
            var token = _tokenService.GenerateToken(user);

            return new AuthResponseDto 
            { 
                Token = token,
                Name = user.Name,
                Email= user.Email,
            };

        }

        //private helper - keeps mapping logic in one place
        private UserResponseDto MapToDto(User user)
        {
            return new UserResponseDto 
            { 
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                CreatedAt = user.CreatedAt
            };
        }
    }
}
