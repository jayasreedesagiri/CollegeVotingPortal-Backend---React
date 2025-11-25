using College_Voting_Portal.Enum;
using System.ComponentModel.DataAnnotations;

namespace College_Voting_Portal.Models
{

        public class Election
        {
            [Key]
            public int ElectionId { get; set; }

            [Required, StringLength(200)]
            public string? Title { get; set; }  

            [Required, StringLength(100)]
            public string? Position { get; set; }  

            [Required]
            public Department Department { get; set; }

            [Required]
            public DateTime StartDate { get; set; }

            [Required]
            public DateTime EndDate { get; set; }

            [Required]
            public DateTime RegistrationStart { get; set; }

            [Required]
            public DateTime RegistrationEnd { get; set; }

            public bool IsActive { get; set; } = false;

            public ElectionStatus ElectionStatus { get; set; } = ElectionStatus.Upcoming;

            public bool ResultsDeclared { get; set; } = false;

        [Required]
            public int CreatedBy { get; set; } 
            public User? AdminUser { get; set; }

            public ICollection<Candidate>? Candidates { get; set; }
            public ICollection<Vote>? Votes { get; set; }
        }
    }
