using College_Voting_Portal.Enum;

namespace College_Voting_Portal.DTOs
{
    public class ElectionDto
    {
        public int ElectionId { get; set; }
        public string? Title { get; set; }
        public string? Position { get; set; }
        public Department Department { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public DateTime RegistrationStart { get; set; }
        public DateTime RegistrationEnd { get; set; }
        public bool IsActive { get; set; }
        public ElectionStatus ElectionStatus { get; set; }
        public bool ResultsDeclared { get; set; }
        public int CreatedBy { get; set; }
        public string? AdminUserName { get; set; }
    }

    public class CreateElectionDto
    {
        public string? Title { get; set; }
        public string? Position { get; set; }
        public Department Department { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public DateTime RegistrationStart { get; set; }
        public DateTime RegistrationEnd { get; set; }
    }
}