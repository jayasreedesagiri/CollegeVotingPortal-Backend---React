using College_Voting_Portal.DTOs;
using College_Voting_Portal.Enum;

namespace College_Voting_Portal.ServiceInterface
{
    public interface IElectionService
    {
        Task<ElectionDto> CreateElectionAsync(CreateElectionDto createElectionDto, int adminId);
        Task<ElectionDto> UpdateElectionAsync(int electionId, UpdateElectionDto updateElectionDto);
        Task<bool> DeleteElectionAsync(int electionId);
        Task<List<ElectionDto>> GetActiveElectionsAsync();
        Task<List<ElectionDto>> GetActiveElectionsByDepartmentAsync(Department department);
        Task<List<ElectionDto>> GetUpcomingElectionsAsync();
        Task<List<ElectionDto>> GetUpcomingElectionsByDepartmentAsync(Department department);
        Task<List<ElectionDto>> GetCompletedElectionsAsync();
        Task<List<ElectionDto>> GetCompletedElectionsWithDeclaredResultsAsync(Department department);
        Task<object> GetAdminDashboardAsync(string? search = null, string? status = null, string? department = null);
        Task<object> GetStudentDashboardAsync(Department department); 
        Task<object?> GetElectionResultsAsync(int electionId);
        Task<object?> GetVoteMonitoringAsync(int electionId);
        Task<bool> DeclareResultsAsync(int electionId);
        Task<ElectionDto?> GetElectionByIdAsync(int electionId);
        Task<bool> IsRegistrationOpenAsync(int electionId);
        Task<bool> IsVotingActiveAsync(int electionId);
    }
}