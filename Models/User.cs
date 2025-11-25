using College_Voting_Portal.Enum;
using System.ComponentModel.DataAnnotations;

namespace College_Voting_Portal.Models
{
    
        public class User
        {
            [Key]
            public int UserId { get; set; }

            [Required]
            [StringLength(100)]
            public string? UserName { get; set; }

            [Required]
            [EmailAddress]
            [RegularExpression(@"^[a-zA-Z0-9._%+-]+@college\.edu$",
                ErrorMessage = "Only college email addresses (@college.edu) are allowed.")]
            public string? Email { get; set; }

            [Required]
            public string? PasswordHash { get; set; }

            [Required]
            public UserRole Role { get; set; }

            public Student? Student { get; set; }
        }
    }

