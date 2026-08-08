using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UserApi.Dtos;
using UserApi.Models;
using UserApi.Services;

namespace UserApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController(IUserService userService) : ControllerBase
    {

        [HttpGet]
        public async Task<ActionResult<List<UserResponseDto>>> GetUsers()
        => Ok(await userService.GetAllUsersAsync());

        [HttpGet("{id}")]
        public async Task<ActionResult<UserResponseDto>> GetUser(int id)
        {
            var user = await userService.GetUserByIdAsync(id);
            if (user == null)
            {
                return NotFound("User not found.");
            }
            return Ok(user);
        }

        [HttpPost]
        public async Task<ActionResult<UserResponseDto>> CreateUser(CreateUserRequestDto createUserDto)
        {
            var createdUser = await userService.CreateUserAsync(createUserDto);
            return CreatedAtAction(nameof(GetUser), new { id = createdUser.Id }, createdUser);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<bool>> UpdateUser(int id, [FromBody] UpdateUserRequestDto updateUserDto)
        {
            var isUpdated = await userService.UpdateUserAsync(id, updateUserDto);
            if (!isUpdated)
            {
                return NotFound("User not found.");
            }
            return Ok(true);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> DeleteUser(int id)
        {
            var isDeleted = await userService.DeleteUserAsync(id);
            if (!isDeleted)
            {
                return NotFound("User not found.");
            }
            return Ok(true);
        }
    }
}
