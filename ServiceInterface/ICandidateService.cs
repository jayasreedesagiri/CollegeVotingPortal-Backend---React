using College_Voting_Portal.DTOs;
using Microsoft.AspNetCore.Http;

namespace College_Voting_Portal.ServiceInterface
{
    public interface ICandidateService
    {
        Task<CandidateDto> RegisterCandidateAsync(CreateCandidateDto createCandidateDto, IFormFile? candidateImage);
        Task<bool> ApproveCandidateAsync(int candidateId);
        Task<bool> RejectCandidateAsync(int candidateId);
        Task<List<CandidateDto>> GetCandidatesByElectionAsync(int electionId);
        Task<List<CandidateDto>> GetAllCandidatesByElectionAsync(int electionId);
        Task<List<CandidateDto>> GetPendingApprovalsAsync(string? search = null);
        Task<object> GetRegistrationStatusAsync(int studentId);
        Task<bool> IsRegisteredForElectionAsync(int studentId, int electionId);
        Task<List<CandidateDto>> GetApprovalHistoryAsync(string? search = null, int? electionId = null, bool? isApproved = null);
    }
}