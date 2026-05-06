using CollegeManagementSystem.Data.Entities;
using CollegeManagementSystem.Dtos;
using CollegeManagementSystem.Dtos.Request;

namespace CollegeManagementSystem.Services.Interfaces
{
    public interface IModuleService
    {
        public Task<ApiResponse<Module>> AddModuleAsync(ModuleCreateDto moduleCreateDto);
    }
}
