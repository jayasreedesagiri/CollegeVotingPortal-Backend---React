using College_Voting_Portal.Models;

namespace College_Voting_Portal.RepositoryInterface
{
    public interface ICandidateRepository
    {
        Task<Candidate?> GetByIdAsync(int id);
        Task<List<Candidate>> GetByElectionIdAsync(int electionId);
        Task<List<Candidate>> GetPendingApprovalsAsync();
        Task<Candidate?> GetByStudentAndElectionAsync(int studentId, int electionId);
        Task<Candidate?> GetByStudentIdAsync(int studentId);
        Task<List<Candidate>> GetAllCandidatesAsync();
        Task<Candidate> AddAsync(Candidate candidate);
        Task<Candidate> UpdateAsync(Candidate candidate);
        Task DeleteAsync(Candidate candidate);
    }
}