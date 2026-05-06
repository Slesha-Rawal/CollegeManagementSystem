using System.ComponentModel.DataAnnotations;

namespace CollegeManagementSystem.Data.Entities
{
    public class Course
    {
        [Key]
        public int CourseCode { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; } = null!;   
        public string DurationYears { get; set; }

        public List<Module> Modules { get; set; } = [];
    }
}
