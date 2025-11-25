using College_Voting_Portal.Enum;
using System.ComponentModel.DataAnnotations;

namespace College_Voting_Portal.DTOs
{
    public class CompleteRegistrationDto
    {
        [Required]
        [StringLength(100)]
        public string? UserName { get; set; }

        [Required]
        [EmailAddress]
        public string? Email { get; set; }

        [Required]
        [MinLength(6)]
        public string? Password { get; set; }

        [Required]
        public string? CollegeId { get; set; }

        [Required]
        public Department Department { get; set; }

        [Required]
        public Year Year { get; set; }

        public string? ProfileImagePath { get; set; }
    }
}