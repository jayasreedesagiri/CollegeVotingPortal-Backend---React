using College_Voting_Portal.DTOs;
using College_Voting_Portal.Models;
using College_Voting_Portal.RepositoryInterface;
using College_Voting_Portal.ServiceInterface;

namespace College_Voting_Portal.Services
{
    public class VoteService : IVoteService
    {
        private readonly IVoteRepository _voteRepository;
        private readonly ICandidateRepository _candidateRepository;

        public VoteService(IVoteRepository voteRepository, ICandidateRepository candidateRepository)
        {
            _voteRepository = voteRepository;
            _candidateRepository = candidateRepository;
        }

        public async Task<VoteDto> CastVoteAsync(CreateVoteDto createVoteDto)
        {
            var vote = new Vote
            {
                ElectionId = createVoteDto.ElectionId,
                CandidateId = createVoteDto.CandidateId,
                StudentId = createVoteDto.StudentId,
                VotedAt = DateTime.Now
            };

            var createdVote = await _voteRepository.AddAsync(vote);
            
            // Update candidate vote count
            var candidate = await _candidateRepository.GetByIdAsync(createVoteDto.CandidateId);
            if (candidate != null)
            {
                candidate.VoteCount++;
                await _candidateRepository.UpdateAsync(candidate);
            }

            return new VoteDto
            {
                VoteId = createdVote.VoteId,
                VotedAt = createdVote.VotedAt,
                ElectionId = createdVote.ElectionId,
                CandidateId = createdVote.CandidateId,
                StudentId = createdVote.StudentId
            };
        }

        public async Task<List<VoteResultDto>> GetResultsAsync(int electionId)
        {
            var candidates = await _candidateRepository.GetByElectionIdAsync(electionId);
            var totalVotes = candidates.Sum(c => c.VoteCount);

            return candidates.Where(c => c.IsApproved).Select(c => new VoteResultDto
            {
                CandidateId = c.CandidateId,
                CandidateName = c.Student?.User?.UserName,
                CollegeId = c.Student?.CollegeId,
                VoteCount = c.VoteCount,
                VotePercentage = totalVotes > 0 ? (double)c.VoteCount / totalVotes * 100 : 0,
                CandidateUserId = c.Student?.UserId,
                CandidateImagePath = c.CandidateImagePath
            }).OrderByDescending(r => r.VoteCount).ToList();
        }

        public async Task<bool> CanVoteAsync(int studentId, int electionId)
        {
            var existingVote = await _voteRepository.GetByStudentAndElectionAsync(studentId, electionId);
            return existingVote == null;
        }

        public async Task<Vote?> GetStudentVoteAsync(int studentId, int electionId)
        {
            return await _voteRepository.GetByStudentAndElectionAsync(studentId, electionId);
        }
    }
}