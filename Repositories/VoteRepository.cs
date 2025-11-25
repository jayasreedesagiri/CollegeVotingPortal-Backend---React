using College_Voting_Portal.Models;
using College_Voting_Portal.RepositoryInterface;
using Microsoft.EntityFrameworkCore;

namespace College_Voting_Portal.Repositories
{
    public class VoteRepository : IVoteRepository
    {
        private readonly VotingDbContext _context;

        public VoteRepository(VotingDbContext context)
        {
            _context = context;
        }

        public async Task<Vote?> GetByStudentAndElectionAsync(int studentId, int electionId)
        {
            return await _context.Votes
                .FirstOrDefaultAsync(v => v.StudentId == studentId && v.ElectionId == electionId);
        }

        public async Task<List<Vote>> GetByElectionIdAsync(int electionId)
        {
            return await _context.Votes
                .Include(v => v.Student)
                    .ThenInclude(s => s.User)
                .Include(v => v.Candidate)
                    .ThenInclude(c => c.Student)
                        .ThenInclude(s => s.User)
                .Include(v => v.Election)
                .Where(v => v.ElectionId == electionId)
                .ToListAsync();
        }

        public async Task<int> GetVoteCountByCandidateAsync(int candidateId)
        {
            return await _context.Votes
                .CountAsync(v => v.CandidateId == candidateId);
        }

        public async Task<Vote> AddAsync(Vote vote)
        {
            _context.Votes.Add(vote);
            await _context.SaveChangesAsync();
            return vote;
        }
    }
}