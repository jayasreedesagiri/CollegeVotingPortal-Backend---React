using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using College_Voting_Portal.DTOs;
using College_Voting_Portal.ServiceInterface;

namespace College_Voting_Portal.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class StudentController : ControllerBase
    {
        private readonly IStudentService _studentService;

        public StudentController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetStudent(int id)
        {
            try
            {
                var student = await _studentService.GetStudentByIdAsync(id);
                if (student == null)
                    return NotFound(new { message = $"Student with ID {id} not found" });

                return Ok(student);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("{id}/eligibility")]
        public async Task<IActionResult> CheckEligibility(int id)
        {
            var isEligible = await _studentService.IsEligibleForCandidacyAsync(id);
            return Ok(new { IsEligible = isEligible });
        }

        [HttpGet("{studentId}/voted/{electionId}")]
        public async Task<IActionResult> HasVoted(int studentId, int electionId)
        {
            var hasVoted = await _studentService.HasVotedAsync(studentId, electionId);
            return Ok(new { HasVoted = hasVoted });
        }

        [HttpGet("by-user/{userId}")]
        public async Task<IActionResult> GetStudentByUserId(int userId)
        {
            try
            {
                var student = await _studentService.GetStudentByUserIdAsync(userId);
                if (student == null)
                    return NotFound(new { message = $"Student with User ID {userId} not found" });

                return Ok(student);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}