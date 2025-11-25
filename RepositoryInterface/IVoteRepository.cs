using College_Voting_Portal.Models;

namespace College_Voting_Portal.RepositoryInterface
{
    public interface IVoteRepository
    {
        Task<Vote?> GetByStudentAndElectionAsync(int studentId, int electionId);
        Task<List<Vote>> GetByElectionIdAsync(int electionId);
        Task<int> GetVoteCountByCandidateAsync(int candidateId);
        Task<Vote> AddAsync(Vote vote);
    }
}