using College_Voting_Portal.Models;
using College_Voting_Portal.Enum;
using Microsoft.EntityFrameworkCore;
using College_Voting_Portal.RepositoryInterface;

namespace College_Voting_Portal.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly VotingDbContext _context;

        public StudentRepository(VotingDbContext context)
        {
            _context = context;
        }

        public async Task<Student?> GetByIdAsync(int id)
        {
            return await _context.Students
                .Include(s => s.User)
                .FirstOrDefaultAsync(s => s.StudentId == id);
        }

        public async Task<Student?> GetByUserIdAsync(int userId)
        {
            return await _context.Students
                .Include(s => s.User)
                .FirstOrDefaultAsync(s => s.UserId == userId);
        }

        public async Task<Student?> GetByCollegeIdAsync(string collegeId)
        {
            return await _context.Students
                .Include(s => s.User)
                .FirstOrDefaultAsync(s => s.CollegeId == collegeId);
        }

        public async Task<List<Student>> GetByYearAsync(Year year)
        {
            return await _context.Students
                .Include(s => s.User)
                .Where(s => s.Year == year)
                .ToListAsync();
        }

        public async Task<Student> AddAsync(Student student)
        {
            _context.Students.Add(student);
            await _context.SaveChangesAsync();
            return student;
        }

        public async Task<Student> UpdateAsync(Student student)
        {
            _context.Students.Update(student);
            await _context.SaveChangesAsync();
            return student;
        }
    }
}