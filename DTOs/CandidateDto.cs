namespace College_Voting_Portal.DTOs
{
    public class CandidateDto
    {
        public int CandidateId { get; set; }
        public int StudentId { get; set; }
        public int ElectionId { get; set; }
        public string Position { get; set; } = string.Empty;
        public string Manifesto { get; set; } = string.Empty;
        public string? Slogan { get; set; }
        public string? CandidateImagePath { get; set; }
        public bool IsApproved { get; set; }
        public bool IsRejected { get; set; }
        public int VoteCount { get; set; }
        public string? StudentName { get; set; }
        public string? CollegeId { get; set; }
        public string? ElectionTitle { get; set; }
        public string? Department { get; set; }
        public string? Year { get; set; }
    }

    public class CreateCandidateDto
    {
        public int StudentId { get; set; }
        public int ElectionId { get; set; }
        public string? Position { get; set; }
        public string? Manifesto { get; set; }
        public string? Slogan { get; set; }
    }

    public class ApproveCandidateDto
    {
        public int CandidateId { get; set; }
        public bool IsApproved { get; set; }
    }
}