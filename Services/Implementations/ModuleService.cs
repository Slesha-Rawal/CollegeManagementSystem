using CollegeManagementSystem.Data;
using CollegeManagementSystem.Data.Entities;
using CollegeManagementSystem.Dtos;
using CollegeManagementSystem.Dtos.Request;
using CollegeManagementSystem.Services.Interfaces;

namespace CollegeManagementSystem.Services.Implementations
{
    public class ModuleService(AppDBContext dbContext) : IModuleService
    {
        public async Task<ApiResponse<Module>> AddModuleAsync(ModuleCreateDto moduleCreateDto)
        {
            Module module = new Module()
            {
                Title = moduleCreateDto.Title,
                Credit = moduleCreateDto.Credit,
                CourseCode = moduleCreateDto.CourseCode,
            };
            dbContext.Modules.Add(module);
            await dbContext.SaveChangesAsync();
            return new ApiResponse<Module>
            {
                Success = true,
                Message = "Successfully Inserted",
                Data =module
            };
        }
    }
}
