using CollegeManagementSystem.Data.Entities;
using CollegeManagementSystem.Dtos.Request;
using CollegeManagementSystem.Services.Implementations;
using CollegeManagementSystem.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace CollegeManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ModulesController(IModuleService moduleService) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> AddModule(ModuleCreateDto moduleCreateDto)
        {
            var response = await moduleService.AddModuleAsync(moduleCreateDto);
            if (response.Success) {
                return Ok(response);
            }
            return BadRequest(response);
            
        }
    }
}
