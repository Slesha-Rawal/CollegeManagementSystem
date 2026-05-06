using CollegeManagementSystem.Dtos;
using CollegeManagementSystem.Dtos.Request;
using CollegeManagementSystem.Dtos.Response;

namespace CollegeManagementSystem.Services.Interfaces
{
    public interface IAuthService
    {
        Task<ApiResponse<AuthResponseDto>> RegisterStudentAsync(RegisterUserDto dto);
        Task<ApiResponse<AuthResponseDto>> RegisterInstructorAsync(RegisterUserDto dto);
        Task<ApiResponse<AuthResponseDto>> LoginAsync(LoginDto dto);
    }
}