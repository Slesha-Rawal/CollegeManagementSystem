using System.ComponentModel.DataAnnotations;

namespace CollegeManagementSystem.Data.Entities
{
    public class Module
    {
        [Key]
        public int ModuleCode { get; set; }

        [Required]
        [StringLength(50)]
        public string Title { get; set; } = null!;
        public int Credit { get; set; }
        public int CourseCode { get; set; }
        public Course? Course { get; set; }
    }
}
