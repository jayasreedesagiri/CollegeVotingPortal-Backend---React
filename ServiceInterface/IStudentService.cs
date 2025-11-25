using College_Voting_Portal.DTOs;

namespace College_Voting_Portal.ServiceInterface
  {
    public interface IStudentService
    {
        Task<StudentDto> CreateStudentAsync(CreateStudentDto createStudentDto);
        Task<StudentDto?> GetStudentByIdAsync(int studentId);
        Task<StudentDto?> GetStudentByUserIdAsync(int userId);
        Task<bool> IsEligibleForCandidacyAsync(int studentId);
        Task<bool> HasVotedAsync(int studentId, int electionId);
    }
}