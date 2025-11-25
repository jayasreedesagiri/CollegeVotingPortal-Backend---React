using System.ComponentModel.DataAnnotations;

namespace College_Voting_Portal.Models
{
    public class Candidate
        {
            [Key]
            public int CandidateId { get; set; }

            [Required]
            public int StudentId { get; set; }
            public Student? Student { get; set; }

            [Required]
            public int ElectionId { get; set; }
            public Election? Election { get; set; }

            public string? Position { get; set; }

            public string? Manifesto { get; set; }

            public string? Slogan { get; set; }

            public string? CandidateImagePath { get; set; }

            public bool IsApproved { get; set; } = false; 
            
            public bool IsRejected { get; set; } = false;

            public int VoteCount { get; set; } = 0;

            public ICollection<Vote>? Votes { get; set; }
        }
    }
