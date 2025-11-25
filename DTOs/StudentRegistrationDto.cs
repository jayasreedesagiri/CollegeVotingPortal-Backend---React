using College_Voting_Portal.Enum;
using System.ComponentModel.DataAnnotations;

namespace College_Voting_Portal.DTOs
{
    public class StudentRegistrationDto
    {
        [Required]
        [StringLength(100)]
        public string? UserName { get; set; }

        [Required]
        [EmailAddress]
        [RegularExpression(@"^[a-zA-Z0-9._%+-]+@college\.edu$",
            ErrorMessage = "Only college email addresses (@college.edu) are allowed.")]
        public string? Email { get; set; }

        [Required]
        [MinLength(6)]
        public string? Password { get; set; }

        [Required]
        [RegularExpression(@"^[A-Z]{3}[0-9]{2}[A-Z]{2}[0-9]{3}$",
            ErrorMessage = "Invalid College ID format. Use format: ABC12XY123")]
        public string? CollegeId { get; set; }

        [Required]
        public Department Department { get; set; }

        [Required]
        public Year Year { get; set; }

        public string? ProfileImagePath { get; set; }
    }
}