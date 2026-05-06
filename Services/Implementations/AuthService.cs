using CollegeManagementSystem.Data;
using CollegeManagementSystem.Data.Entities;
using CollegeManagementSystem.Dtos;
using CollegeManagementSystem.Dtos.Request;
using CollegeManagementSystem.Dtos.Response;
using CollegeManagementSystem.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace CollegeManagementSystem.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly AppDBContext _context;
        private readonly IConfiguration _config;

        public AuthService(UserManager<User> userManager, RoleManager<IdentityRole> roleManager, AppDBContext context, IConfiguration config)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _context = context;
            _config = config;
        }

        public async Task<ApiResponse<AuthResponseDto>> RegisterStudentAsync(RegisterUserDto dto)
        {
            var existingUser = await _userManager.FindByEmailAsync(dto.Email);
            if (existingUser != null)
                return new ApiResponse<AuthResponseDto> { Success = false, Message = "Email already exists" };

            var user = new User
            {
                UserName = dto.UserName,
                Email = dto.Email,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                PhoneNumber = dto.PhoneNumber
            };

            var result = await _userManager.CreateAsync(user, dto.Password);
            if (!result.Succeeded)
                return new ApiResponse<AuthResponseDto> { Success = false, Message = string.Join("; ", result.Errors.Select(e => e.Description)) };

            if (!await _roleManager.RoleExistsAsync("Student"))
                await _roleManager.CreateAsync(new IdentityRole("Student"));

            await _userManager.AddToRoleAsync(user, "Student");

            var student = new Student
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                Phone = dto.PhoneNumber ?? "",
                DateOfBirth = dto.DateOfBirth ?? DateTime.UtcNow
            };
            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            return new ApiResponse<AuthResponseDto>
            {
                Success = true,
                Message = "Student registered successfully",
                Data = await GenerateAuthResponse(user)
            };
        }

        public async Task<ApiResponse<AuthResponseDto>> RegisterInstructorAsync(RegisterUserDto dto)
        {
            var existingUser = await _userManager.FindByEmailAsync(dto.Email);
            if (existingUser != null)
                return new ApiResponse<AuthResponseDto> { Success = false, Message = "Email already exists" };

            var user = new User
            {
                UserName = dto.UserName,
                Email = dto.Email,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                PhoneNumber = dto.PhoneNumber
            };

            var result = await _userManager.CreateAsync(user, dto.Password);
            if (!result.Succeeded)
                return new ApiResponse<AuthResponseDto> { Success = false, Message = string.Join("; ", result.Errors.Select(e => e.Description)) };

            if (!await _roleManager.RoleExistsAsync("Instructor"))
                await _roleManager.CreateAsync(new IdentityRole("Instructor"));

            await _userManager.AddToRoleAsync(user, "Instructor");

            var instructor = new Instructor
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                HireDate = dto.HireDate ?? DateTime.UtcNow
            };
            _context.Instructors.Add(instructor);
            await _context.SaveChangesAsync();

            return new ApiResponse<AuthResponseDto>
            {
                Success = true,
                Message = "Instructor registered successfully",
                Data = await GenerateAuthResponse(user)
            };
        }

        public async Task<ApiResponse<AuthResponseDto>> LoginAsync(LoginDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null || !await _userManager.CheckPasswordAsync(user, dto.Password))
                return new ApiResponse<AuthResponseDto> { Success = false, Message = "Invalid email or password" };

            return new ApiResponse<AuthResponseDto>
            {
                Success = true,
                Message = "Logged in successfully",
                Data = await GenerateAuthResponse(user)
            };
        }

        private async Task<AuthResponseDto> GenerateAuthResponse(User user)
        {
            var roles = await _userManager.GetRolesAsync(user);
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Email, user.Email!),
                new Claim(ClaimTypes.Name, user.UserName!)
            };

            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var durationInMinutes = _config.GetValue<int>("Jwt:DurationInMinutes", 60);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(durationInMinutes),
                signingCredentials: creds
            );

            return new AuthResponseDto
            {
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                Email = user.Email!,
                UserName = user.UserName!,
                Roles = roles.ToList()
            };
        }
    }
}
