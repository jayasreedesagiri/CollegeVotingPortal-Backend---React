using College_Voting_Portal.Enum;
using System.ComponentModel.DataAnnotations;

namespace College_Voting_Portal.Models
{
  
        public class Student
        {
            [Key]
            public int StudentId { get; set; }

            [Required]
            public int UserId { get; set; }
            public User? User { get; set; }

            [Required]
            [RegularExpression(@"^[A-Z]{3}[0-9]{2}[A-Z]{2}[0-9]{3}$",
                ErrorMessage = "Invalid College ID format.")]
            public string? CollegeId { get; set; } 

            [Required]
            public Department Department { get; set; }

            [Required]
            public Year Year { get; set; }

            public string? ProfileImagePath { get; set; }

            public ICollection<Vote>? Votes { get; set; }
            public ICollection<Candidate>? CandidateRegistrations { get; set; }
        }
    }

