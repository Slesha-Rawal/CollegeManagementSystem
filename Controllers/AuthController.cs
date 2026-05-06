using CollegeManagementSystem.Dtos.Request;
using CollegeManagementSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CollegeManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register-student")]
        public async Task<IActionResult> RegisterStudent(RegisterUserDto dto)
        {
            var result = await _authService.RegisterStudentAsync(dto);
            if (result.Success)
                return Ok(result);
            return BadRequest(result);
        }

        [HttpPost("register-instructor")]
        public async Task<IActionResult> RegisterInstructor(RegisterUserDto dto)
        {
            var result = await _authService.RegisterInstructorAsync(dto);
            if (result.Success)
                return Ok(result);
            return BadRequest(result);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var result = await _authService.LoginAsync(dto);
            if (result.Success)
                return Ok(result);
            return BadRequest(result);
        }
    }
}
