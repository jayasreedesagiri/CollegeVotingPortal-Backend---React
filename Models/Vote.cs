using System.ComponentModel.DataAnnotations;

namespace College_Voting_Portal.Models
{
    
        public class Vote
        {
            [Key]
            public int VoteId { get; set; }

            [Required]
            public DateTime VotedAt { get; set; } = DateTime.Now;

            [Required]
            public int ElectionId { get; set; }
            public Election? Election { get; set; }

            [Required]
            public int CandidateId { get; set; }
            public Candidate? Candidate { get; set; }

            [Required]
            public int StudentId { get; set; }
            public Student? Student { get; set; }
        }
    }


