using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using College_Voting_Portal.DTOs;
using College_Voting_Portal.RepositoryInterface;
using System.Security.Claims;
using College_Voting_Portal.ServiceInterface;

namespace College_Voting_Portal.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VoteController : ControllerBase
    {
        private readonly IVoteService _voteService;
        private readonly IStudentRepository _studentRepository;
        private readonly IElectionRepository _electionRepository;

        public VoteController(IVoteService voteService, IStudentRepository studentRepository, IElectionRepository electionRepository)
        {
            _voteService = voteService;
            _studentRepository = studentRepository;
            _electionRepository = electionRepository;
        }

        [HttpPost]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> CastVote([FromForm] CreateVoteDto createVoteDto)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var student = await _studentRepository.GetByUserIdAsync(userId);
            var election = await _electionRepository.GetByIdAsync(createVoteDto.ElectionId);
            
            if (student == null || election == null)
                return NotFound();
                
            if (student.Department != election.Department)
                return Forbid("You can only vote in elections from your department.");
                
            if (student.StudentId != createVoteDto.StudentId)
                return Forbid("You can only vote for yourself.");

            // Check if voting is active for this election
            var now = DateTime.Now;
            if (now < election.StartDate || now > election.EndDate)
                return BadRequest($"Access Denied - Election is not active for voting. Current: {now}, Start: {election.StartDate}, End: {election.EndDate}");

            var canVote = await _voteService.CanVoteAsync(createVoteDto.StudentId, createVoteDto.ElectionId);
            if (!canVote)
                return BadRequest("Student has already voted in this election");

            var vote = await _voteService.CastVoteAsync(createVoteDto);
            return Ok(vote);
        }

        [HttpGet("results/{electionId}")]
        [Authorize]
        public async Task<IActionResult> GetResults(int electionId)
        {
            var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
            var election = await _electionRepository.GetByIdAsync(electionId);
            
            if (election == null)
                return NotFound();

            if (userRole == "Student")
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
                var student = await _studentRepository.GetByUserIdAsync(userId);
                
                if (student == null || student.Department != election.Department)
                    return Forbid("You can only view results from your department.");
                    
                if (!election.ResultsDeclared)
                    return Forbid("Results have not been declared yet.");
            }

            var results = await _voteService.GetResultsAsync(electionId);
            return Ok(results);
        }

        [HttpGet("can-vote/{studentId}/{electionId}")]
        public async Task<IActionResult> CanVote(int studentId, int electionId)
        {
            var canVote = await _voteService.CanVoteAsync(studentId, electionId);
            return Ok(new { CanVote = canVote });
        }

        [HttpGet("student-vote/{studentId}/{electionId}")]
        public async Task<IActionResult> GetStudentVote(int studentId, int electionId)
        {
            var vote = await _voteService.GetStudentVoteAsync(studentId, electionId);
            if (vote == null)
                return NotFound("Vote not found");
            return Ok(new { candidateId = vote.CandidateId });
        }
    }
}