using EstiMateDB.Services;
using EstiMateDB.Models;
using Microsoft.AspNetCore.Mvc;
using EstiMateDB.DTOs;
using System.Threading.Tasks;

namespace EstiMateDB.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly UserService _userService;

        public UsersController(UserService userService)
        {
            _userService = userService;
        }

        // POST api/Users/register
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] UserRegisterDto userDto)
        {
            if (!ModelState.IsValid || userDto.RoleId == 0) return BadRequest("The role isn't specified or incorrect data.");

            var createdUserDto = await _userService.RegisterUserAsync(userDto);
            return CreatedAtAction(nameof(GetUserById), new { id = createdUserDto.Id }, createdUserDto);
        }

        // GET api/Users/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(int id)
        {
            var user = await _userService.GetUserByIdAsync(id);
            if (user == null) return NotFound();

            return Ok(user);
        }
    }
}