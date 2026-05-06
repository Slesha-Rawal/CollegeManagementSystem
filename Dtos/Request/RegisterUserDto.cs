using System.ComponentModel.DataAnnotations;

namespace CollegeManagementSystem.Dtos.Request
{
    public class RegisterUserDto
    {
        [Required]
        public string UserName { get; set; }
        [Required,EmailAddress]
        public string Email { get; set; }
        [Required,StringLength(50)]
        public string FirstName { get; set; }
        [Required,StringLength(30)]
        public string LastName { get; set; }    
        public string PhoneNumber { get; set; }
        [Required,StringLength(100,MinimumLength = 8)]
        public string Password { get; set; }    
        public DateTime? DateOfBirth { get; set; }
        public DateTime? HireDate { get; set; }

    }
}
