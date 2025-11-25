using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using College_Voting_Portal.DTOs;
using College_Voting_Portal.ServiceInterface;
using College_Voting_Portal.RepositoryInterface;
using College_Voting_Portal.Enum;
using System.Security.Claims;

namespace College_Voting_Portal.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ElectionController : ControllerBase
    {
        private readonly IElectionService _electionService;
        private readonly IStudentRepository _studentRepository;
        private readonly IElectionRepository _electionRepository;
        private readonly ICandidateService _candidateService;

        public ElectionController(IElectionService electionService, IStudentRepository studentRepository, IElectionRepository electionRepository, ICandidateService candidateService)
        {
            _electionService = electionService;
            _studentRepository = studentRepository;
            _electionRepository = electionRepository;
            _candidateService = candidateService;
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateElection([FromForm] CreateElectionDto createElectionDto)
        {
            // Get admin ID from JWT token
            var adminId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
            
            var election = await _electionService.CreateElectionAsync(createElectionDto, adminId);
            return Ok(election);
        }

        [HttpGet("dashboard")]
        [Authorize]
        public async Task<IActionResult> GetDashboard([FromQuery] string? search, [FromQuery] string? status, [FromQuery] string? department)
        {
            var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
            
            if (userRole == "Admin")
            {
                var dashboard = await _electionService.GetAdminDashboardAsync(search, status, department);
                return Ok(dashboard);
            }
            else if (userRole == "Student")
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
                var student = await _studentRepository.GetByUserIdAsync(userId);
                
                if (student == null)
                    return NotFound();
                    
                var dashboard = await _electionService.GetStudentDashboardAsync(student.Department);
                return Ok(dashboard);
            }
            
            return Forbid();
        }

        [HttpGet("admin-dashboard-data")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAdminDashboardData([FromQuery] string? search, [FromQuery] string? status, [FromQuery] string? department)
        {
            var dashboard = await _electionService.GetAdminDashboardAsync(search, status, department);
            var pendingCandidates = await _candidateService.GetPendingApprovalsAsync(search);
            var approvalHistory = await _candidateService.GetApprovalHistoryAsync();
            
            return Ok(new
            {
                Dashboard = dashboard,
                PendingCandidates = pendingCandidates,
                ApprovalHistory = approvalHistory
            });
        }

        [HttpGet("active")]
        [Authorize]
        public async Task<IActionResult> GetActiveElections()
        {
            var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
            
            if (userRole == "Admin")
            {
                var elections = await _electionService.GetActiveElectionsAsync();
                return Ok(elections);
            }
            else if (userRole == "Student")
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
                var student = await _studentRepository.GetByUserIdAsync(userId);
                
                if (student == null)
                    return NotFound();
                    
                var elections = await _electionService.GetActiveElectionsByDepartmentAsync(student.Department);
                return Ok(elections);
            }
            
            return Forbid();
        }

        [HttpGet("upcoming")]
        [Authorize]
        public async Task<IActionResult> GetUpcomingElections()
        {
            var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
            
            if (userRole == "Admin")
            {
                var elections = await _electionService.GetUpcomingElectionsAsync();
                return Ok(elections);
            }
            else if (userRole == "Student")
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
                var student = await _studentRepository.GetByUserIdAsync(userId);
                
                if (student == null)
                    return NotFound();
                    
                var elections = await _electionService.GetUpcomingElectionsByDepartmentAsync(student.Department);
                return Ok(elections);
            }
            
            return Forbid();
        }

        [HttpGet("completed")]
        [Authorize]
        public async Task<IActionResult> GetCompletedElections()
        {
            var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
            
            if (userRole == "Admin")
            {
                var elections = await _electionService.GetCompletedElectionsAsync();
                return Ok(elections);
            }
            else if (userRole == "Student")
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
                var student = await _studentRepository.GetByUserIdAsync(userId);
                
                if (student == null)
                    return NotFound();
                    
                var elections = await _electionService.GetCompletedElectionsWithDeclaredResultsAsync(student.Department);
                return Ok(elections);
            }
            
            return Forbid();
        }

        [HttpGet("all")]
        [Authorize]
        public async Task<IActionResult> GetAllElections()
        {
            var elections = await _electionRepository.GetAllAsync();
            return Ok(elections);
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> GetElection(int id)
        {
            var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
            var election = await _electionService.GetElectionByIdAsync(id);
            
            if (election == null)
                return NotFound();

            if (userRole == "Student")
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
                var student = await _studentRepository.GetByUserIdAsync(userId);
                
                if (student == null || student.Department != election.Department)
                    return Forbid("You can only access elections from your department.");
            }

            return Ok(election);
        }

        [HttpGet("{id}/registration-status")]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> GetRegistrationStatus(int id)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var student = await _studentRepository.GetByUserIdAsync(userId);
            var election = await _electionRepository.GetByIdAsync(id);
            
            if (student == null || election == null)
                return NotFound();
                
            if (student.Department != election.Department)
                return Forbid("You can only check registration status for your department elections.");
                
            if (student.Year != Year.Fourth)
                return Forbid("Only 4th year students can check registration status.");

            var isOpen = await _electionService.IsRegistrationOpenAsync(id);
            return Ok(new { IsRegistrationOpen = isOpen });
        }

        [HttpGet("{id}/voting-status")]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> GetVotingStatus(int id)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var student = await _studentRepository.GetByUserIdAsync(userId);
            var election = await _electionRepository.GetByIdAsync(id);
            
            if (student == null || election == null)
                return NotFound();
                
            if (student.Department != election.Department)
                return Forbid("You can only check voting status for your department elections.");

            var isActive = await _electionService.IsVotingActiveAsync(id);
            return Ok(new { IsVotingActive = isActive });
        }



        [HttpGet("{id}/vote-monitoring")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetVoteMonitoring(int id)
        {
            var monitoring = await _electionService.GetVoteMonitoringAsync(id);
            return Ok(monitoring);
        }

        [HttpPost("{id}/declare-results")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeclareResults(int id)
        {
            var result = await _electionService.DeclareResultsAsync(id);
            if (!result)
                return NotFound("Election not found or results already declared.");
                
            return Ok(new { Message = "Results declared successfully." });
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateElection(int id, [FromForm] UpdateElectionDto updateElectionDto)
        {
            try
            {
                var election = await _electionService.UpdateElectionAsync(id, updateElectionDto);
                return Ok(election);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteElection(int id)
        {
            try
            {
                var result = await _electionService.DeleteElectionAsync(id);
                if (!result)
                    return NotFound("Election not found.");
                    
                return Ok(new { Message = "Election deleted successfully." });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("{id}/details")]
        [Authorize]
        public async Task<IActionResult> GetElectionDetails(int id, [FromQuery] int? userId)
        {
            try
            {
                var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
                var election = await _electionService.GetElectionByIdAsync(id);
                
                if (election == null)
                    return NotFound();

                var now = DateTime.Now;
                var startDate = election.StartDate;
                var endDate = election.EndDate;
                var isVotingActive = now >= startDate && now <= endDate;

                var candidates = await _candidateService.GetCandidatesByElectionAsync(id);
                
                var response = new
                {
                    Election = election,
                    Candidates = candidates,
                    VotingStatus = new { IsVotingActive = isVotingActive }
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }
    }
}