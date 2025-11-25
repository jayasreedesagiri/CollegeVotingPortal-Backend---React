using College_Voting_Portal.Models;
using College_Voting_Portal.RepositoryInterface;
using Microsoft.EntityFrameworkCore;

namespace College_Voting_Portal.Repositories
{
    public class CandidateRepository : ICandidateRepository
    {
        private readonly VotingDbContext _context;

        public CandidateRepository(VotingDbContext context)
        {
            _context = context;
        }

        public async Task<Candidate?> GetByIdAsync(int id)
        {
            return await _context.Candidates
                .Include(c => c.Student)
                    .ThenInclude(s => s.User)
                .Include(c => c.Election)
                .FirstOrDefaultAsync(c => c.CandidateId == id);
        }

        public async Task<List<Candidate>> GetByElectionIdAsync(int electionId)
        {
            return await _context.Candidates
                .Include(c => c.Student)
                    .ThenInclude(s => s.User)
                .Include(c => c.Election)
                .Where(c => c.ElectionId == electionId)
                .ToListAsync();
        }

        public async Task<List<Candidate>> GetPendingApprovalsAsync()
        {
            var candidates = await _context.Candidates
                .Include(c => c.Student)
                    .ThenInclude(s => s.User)
                .Include(c => c.Election)
                .Where(c => !c.IsApproved && !c.IsRejected)
                .ToListAsync();
                

            
            return candidates;
        }

        public async Task<Candidate?> GetByStudentAndElectionAsync(int studentId, int electionId)
        {
            return await _context.Candidates
                .FirstOrDefaultAsync(c => c.StudentId == studentId && c.ElectionId == electionId);
        }

        public async Task<Candidate> AddAsync(Candidate candidate)
        {
            _context.Candidates.Add(candidate);
            await _context.SaveChangesAsync();
            return candidate;
        }

        public async Task<Candidate> UpdateAsync(Candidate candidate)
        {
            _context.Candidates.Update(candidate);
            await _context.SaveChangesAsync();
            
            return candidate;
        }

        public async Task<Candidate?> GetByStudentIdAsync(int studentId)
        {
            return await _context.Candidates
                .Include(c => c.Election)
                .FirstOrDefaultAsync(c => c.StudentId == studentId);
        }

        public async Task<List<Candidate>> GetAllCandidatesAsync()
        {
            return await _context.Candidates
                .Include(c => c.Student)
                    .ThenInclude(s => s.User)
                .Include(c => c.Election)
                .ToListAsync();
        }

        public async Task DeleteAsync(Candidate candidate)
        {
            _context.Candidates.Remove(candidate);
            await _context.SaveChangesAsync();
        }
    }
}