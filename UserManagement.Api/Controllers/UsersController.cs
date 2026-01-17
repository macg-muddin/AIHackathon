using Microsoft.AspNetCore.Mvc;
using UserManagement.Application.Abstractions;
using UserManagement.Application.DTOs;
using UserManagement.Application.Common;

namespace UserManagement.Api.Controllers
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

        [HttpPost("register")]
        [ProducesResponseType(typeof(UserResponseDto), 200)]
        [ProducesResponseType(typeof(string), 400)]
        public async Task<IActionResult> Register([FromBody] RegisterUserRequestDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _userService.RegisterUserAsync(request);

            if (!result.IsSuccess)
            {
                return BadRequest(new { result.ErrorCode, result.Message });
            }

            return Ok(result.Value);
        }

        [HttpPut("update")]
        public async Task<IActionResult> Update([FromBody] UpdateUserRequestDto request)
        {
            var result = await _userService.UpdateUserAsync(request);
            if (!result.IsSuccess)
            {
                if (result.ErrorCode == "USER_NOT_FOUND") return NotFound(result);
                return BadRequest(result);
            }

            return Ok(result);
        }

        [HttpPost("admin/create")]
        public async Task<IActionResult> AdminCreate([FromBody] AdminCreateUserRequestDto request)
        {
            // In a real scenario, we would have [Authorize(Roles = "Administrator")]
            // For now, we simulate the logic.
            var result = await _userService.AdminCreateUserAsync(request);
            if (!result.IsSuccess)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }
    }
}
