using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using College_Voting_Portal.DTOs;
using College_Voting_Portal.ServiceInterface;
using College_Voting_Portal.RepositoryInterface;
using System.Security.Claims;

namespace College_Voting_Portal.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CandidateController : ControllerBase
    {
        private readonly ICandidateService _candidateService;
        private readonly IStudentRepository _studentRepository;
        private readonly IElectionRepository _electionRepository;

        public CandidateController(ICandidateService candidateService, IStudentRepository studentRepository, IElectionRepository electionRepository)
        {
            _candidateService = candidateService;
            _studentRepository = studentRepository;
            _electionRepository = electionRepository;
        }

        [HttpPost("register")]
        [Authorize(Roles = "Student")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> RegisterCandidate([FromForm] CreateCandidateDto createCandidateDto, IFormFile? candidateImage)
        {
            try
            {
                var candidate = await _candidateService.RegisterCandidateAsync(createCandidateDto, candidateImage);
                return Ok(new { message = "Your registration has been submitted for approval.", candidate });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id}/approve")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ApproveCandidate(int id)
        {
            var result = await _candidateService.ApproveCandidateAsync(id);
            if (!result)
                return NotFound();

            return Ok();
        }

        [HttpDelete("{id}/reject")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> RejectCandidate(int id)
        {
            var result = await _candidateService.RejectCandidateAsync(id);
            if (!result)
                return NotFound();

            return Ok();
        }

        [HttpGet("election/{electionId}")]
        [Authorize]
        public async Task<IActionResult> GetCandidatesByElection(int electionId)
        {
            try
            {
                var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
                var election = await _electionRepository.GetByIdAsync(electionId);
                
                if (election == null)
                    return NotFound();

                // For students, check department access
                if (userRole == "Student")
                {
                    var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
                    var student = await _studentRepository.GetByUserIdAsync(userId);
                    
                    if (student == null)
                        return NotFound();
                        
                    if (student.Department != election.Department)
                        return Forbid("You can only view candidates from your department.");
                }
                // Admins can view all candidates (approved and pending)
                if (userRole == "Admin")
                {
                    var allCandidates = await _candidateService.GetAllCandidatesByElectionAsync(electionId);
                    return Ok(allCandidates);
                }

                var candidates = await _candidateService.GetCandidatesByElectionAsync(electionId);
                return Ok(candidates);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("pending-approvals")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetPendingApprovals([FromQuery] string? search)
        {
            var candidates = await _candidateService.GetPendingApprovalsAsync(search);
            return Ok(candidates);
        }

        [HttpGet("registration-status/{studentId}")]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> GetRegistrationStatus(int studentId)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var student = await _studentRepository.GetByUserIdAsync(userId);
            
            if (student == null || student.StudentId != studentId)
                return Forbid("You can only check your own registration status.");

            var status = await _candidateService.GetRegistrationStatusAsync(studentId);
            return Ok(status);
        }

        [HttpGet("approval-history")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetApprovalHistory([FromQuery] string? search, [FromQuery] int? electionId, [FromQuery] bool? isApproved)
        {
            var history = await _candidateService.GetApprovalHistoryAsync(search, electionId, isApproved);
            return Ok(history);
        }

        [HttpGet("is-registered/{studentId}/{electionId}")] 
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> IsRegisteredForElection(int studentId, int electionId)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var student = await _studentRepository.GetByUserIdAsync(userId);
            
            if (student == null || student.StudentId != studentId)
                return Forbid("You can only check your own registration status.");

            var isRegistered = await _candidateService.IsRegisteredForElectionAsync(studentId, electionId);
            return Ok(new { IsRegistered = isRegistered });
        }
    }
}