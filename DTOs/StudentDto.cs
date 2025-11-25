using College_Voting_Portal.Enum;

namespace College_Voting_Portal.DTOs
{
    public class StudentDto
    {
        public int StudentId { get; set; }
        public int UserId { get; set; }
        public string? CollegeId { get; set; }
        public Department Department { get; set; }
        public Year Year { get; set; }
        public string? ProfileImagePath { get; set; }
        public string? UserName { get; set; }
        public string? Email { get; set; }
    }

    public class CreateStudentDto
    {
        public int UserId { get; set; }
        public string? CollegeId { get; set; }
        public Department Department { get; set; }
        public Year Year { get; set; }
        public string? ProfileImagePath { get; set; }
    }
}