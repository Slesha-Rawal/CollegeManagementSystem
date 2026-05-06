using System.ComponentModel.DataAnnotations;

namespace CollegeManagementSystem.Dtos.Request
{
    public class ModuleCreateDto
    {
        [Required]
        public string Title { get; set; }
        [Range(10, 30)]
        public int Credit { get; set; } 
        public int CourseCode { get; set; }
    }
}
