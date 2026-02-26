using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using BankAccountManager.Application.Services;
using BankAccountManager.Application.DTOs;

namespace BankAccountManager.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly UserService _userService;
        public UserController(UserService userService)
        {
            _userService = userService;
        }

        // GET: api/User
        [HttpGet]
        public async Task<IActionResult> GetAllUsersAsync()
        {
            var users = await _userService.GetAllUsersAsync();
            return Ok(users);
        }

        // GET: api/User/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserByIdAsync(int id)
        {
            var userById = await _userService.GetUserbyIdAsync(id);
            return Ok(userById);
        }

        // POST: api/User
        [HttpPost]
        public async Task<IActionResult> AddUserAsync([FromBody] CreateUserDto dto)
        {
            var addUser = await _userService.AddUserAsync(dto.Name, dto.Email);
            return Ok(addUser);
        }

        // PUT: api/User/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUserAsync([FromRoute] int id,[FromBody] UpdateUserDto dto)
        {
            var updateUser = await _userService.UpdateUserAsync(id, dto.Name, dto.Email);
            return Ok(updateUser);
        }

        // DELETE: api/User/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUserAsync(int id)
        {
            var deleteUser = await _userService.DeleteUserAsync(id);
            return Ok(deleteUser);
        }

    }
}
