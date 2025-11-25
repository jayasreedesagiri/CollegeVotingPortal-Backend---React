using College_Voting_Portal.Models;
using College_Voting_Portal.Enum;

namespace College_Voting_Portal.RepositoryInterface
{
    public interface IElectionRepository
    {
        Task<Election?> GetByIdAsync(int id);
        Task<List<Election>> GetAllAsync();
        Task<List<Election>> GetActiveAsync();
        Task<List<Election>> GetActiveByDepartmentAsync(Department department);
        Task<List<Election>> GetUpcomingAsync();
        Task<List<Election>> GetUpcomingByDepartmentAsync(Department department);
        Task<List<Election>> GetCompletedAsync();
        Task<List<Election>> GetCompletedByDepartmentAsync(Department department);
        Task<List<Election>> GetFilteredElectionsAsync(string? search = null, string? status = null, string? department = null);
        Task<List<Election>> GetByDepartmentAsync(Department department);
        Task<Election> AddAsync(Election election);
        Task<Election> UpdateAsync(Election election);
        Task<bool> DeleteAsync(int id);
    }
}