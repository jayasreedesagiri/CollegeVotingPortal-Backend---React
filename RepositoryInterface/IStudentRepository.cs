using College_Voting_Portal.Models;
using College_Voting_Portal.Enum;

namespace College_Voting_Portal.RepositoryInterface
{
    public interface IStudentRepository
    {
        Task<Student?> GetByIdAsync(int id);
        Task<Student?> GetByUserIdAsync(int userId);
        Task<Student?> GetByCollegeIdAsync(string collegeId);
        Task<List<Student>> GetByYearAsync(Year year);
        Task<Student> AddAsync(Student student);
        Task<Student> UpdateAsync(Student student);
    }
}