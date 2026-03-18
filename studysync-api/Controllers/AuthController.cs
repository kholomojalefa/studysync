using Microsoft.AspNetCore.Mvc;
using StudySync.DTOs;
using StudySync.Interfaces;

namespace StudySync.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;

        public AuthController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginDto dto)
        {
            var response = _userService.Login(dto);

            if (response == null)
                return Unauthorized("Invalid email or password");

            return Ok(response);
        }
    }
}
