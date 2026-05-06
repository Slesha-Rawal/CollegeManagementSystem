using System;
using System.ComponentModel.DataAnnotations;

namespace CollegeManagementSystem.Data.Entities
{
    public class Student
    {
        [Key]
        public int StudentCode { get; set; }

        [Required]
        [StringLength(50)]
        public string FirstName { get; set; } = null!;

        [Required]
        [StringLength(50)]
        public string LastName { get; set; } = null!;

        public DateTime DateOfBirth { get; set; }

        [Required]
        [StringLength(50)]
        public string Phone { get; set; } = null!;

        [Required]
        [StringLength(50)]
        public string Email { get; set; } = null!;
    }
}
