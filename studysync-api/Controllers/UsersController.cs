using Microsoft.AspNetCore.Mvc;
using StudySync.DTOs;
using StudySync.Interfaces;

namespace StudySync.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public IActionResult GetAllUsers()
        {
            var users = _userService.GetAllUsers();
            return Ok(users);
        }

        [HttpPost]
        public ActionResult CreateUser([FromBody] CreateUserDto dto)
        {
            var user = _userService.CreateUser(dto);
            return CreatedAtAction(nameof(GetAllUsers), new { id = user.Id}, user);
        }
    }
}
