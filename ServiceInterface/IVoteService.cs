using College_Voting_Portal.DTOs;
using College_Voting_Portal.Models;

namespace College_Voting_Portal.ServiceInterface
{
    public interface IVoteService
    {
        Task<VoteDto> CastVoteAsync(CreateVoteDto createVoteDto);
        Task<List<VoteResultDto>> GetResultsAsync(int electionId);
        Task<bool> CanVoteAsync(int studentId, int electionId);
        Task<Vote?> GetStudentVoteAsync(int studentId, int electionId);
    }
}