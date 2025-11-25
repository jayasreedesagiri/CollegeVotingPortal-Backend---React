namespace College_Voting_Portal.DTOs
{
    public class VoteDto
    {
        public int VoteId { get; set; }
        public DateTime VotedAt { get; set; }
        public int ElectionId { get; set; }
        public int CandidateId { get; set; }
        public int StudentId { get; set; }
        public string? ElectionTitle { get; set; }
        public string? CandidateName { get; set; }
        public string? VoterName { get; set; }
    }

    public class CreateVoteDto
    {
        public int ElectionId { get; set; }
        public int CandidateId { get; set; }
        public int StudentId { get; set; }
    }

    public class VoteResultDto
    {
        public int CandidateId { get; set; }
        public string? CandidateName { get; set; }
        public string? CollegeId { get; set; }
        public int VoteCount { get; set; }
        public double VotePercentage { get; set; }
        public int? CandidateUserId { get; set; }
        public string? CandidateImagePath { get; set; }
    }
}