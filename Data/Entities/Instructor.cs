using System;
using System.ComponentModel.DataAnnotations;

namespace CollegeManagementSystem.Data.Entities
{
    public class Instructor
    {
        [Key]
        public int InstructorCode { get; set; }

        [Required]
        [StringLength(50)]
        public string FirstName { get; set; } = null!;

        [Required]
        [StringLength(50)]
        public string LastName { get; set; } = null!;

        [Required]
        [StringLength(50)]
        public string Email { get; set; } = null!;

        public DateTime HireDate { get; set; }
    }
}
