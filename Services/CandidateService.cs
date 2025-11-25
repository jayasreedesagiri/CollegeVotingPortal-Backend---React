using College_Voting_Portal.DTOs;
using College_Voting_Portal.Models;
using College_Voting_Portal.ServiceInterface;
using College_Voting_Portal.RepositoryInterface;
using College_Voting_Portal.Enum;
using Microsoft.AspNetCore.Http;

namespace College_Voting_Portal.Services
{
    public class CandidateService : ICandidateService
    {
        private readonly ICandidateRepository _candidateRepository;
        private readonly IStudentRepository _studentRepository;
        private readonly IElectionRepository _electionRepository;
        private readonly IFileService _fileService;

        public CandidateService(ICandidateRepository candidateRepository, IStudentRepository studentRepository, IElectionRepository electionRepository, IFileService fileService)
        {
            _candidateRepository = candidateRepository;
            _studentRepository = studentRepository;
            _electionRepository = electionRepository;
            _fileService = fileService;
        }

        public async Task<CandidateDto> RegisterCandidateAsync(CreateCandidateDto createCandidateDto, IFormFile? candidateImage)
        {
            var student = await _studentRepository.GetByIdAsync(createCandidateDto.StudentId);
            if (student == null)
            {
                throw new InvalidOperationException("Student not found.");
            }
            
            if (student.Year != Year.Fourth)
            {
                throw new InvalidOperationException($"Only 4th year students can register as candidates. Current year: {student.Year}");
            }

            var election = await _electionRepository.GetByIdAsync(createCandidateDto.ElectionId);
            if (election == null)
            {
                throw new InvalidOperationException("Election not found.");
            }

            if (student.Department != election.Department)
            {
                throw new InvalidOperationException("Students can only register for elections in their department.");
            }

            if (DateTime.Now < election.RegistrationStart || DateTime.Now > election.RegistrationEnd)
            {
                throw new InvalidOperationException("Registration period is not active.");
            }

            // Check if student already registered for this election
            var existingCandidate = await _candidateRepository.GetByStudentAndElectionAsync(createCandidateDto.StudentId, createCandidateDto.ElectionId);
            if (existingCandidate != null)
            {
                throw new InvalidOperationException("You have already registered for this election.");
            }

            // Check if student already registered for any other election
            var anyExistingRegistration = await _candidateRepository.GetByStudentIdAsync(createCandidateDto.StudentId);
            if (anyExistingRegistration != null)
            {
                throw new InvalidOperationException("You can only register for one election. You are already registered for another election.");
            }

            // Handle image upload using FileService
            string? imagePath = null;
            if (candidateImage != null)
            {
                imagePath = await _fileService.SaveImageAsync(candidateImage, "candidate-images");
            }

            var candidate = new Candidate
            {
                StudentId = createCandidateDto.StudentId,
                ElectionId = createCandidateDto.ElectionId,
                Position = createCandidateDto.Position ?? election.Position,
                Manifesto = createCandidateDto.Manifesto ?? "No manifesto provided",
                Slogan = createCandidateDto.Slogan,
                CandidateImagePath = imagePath,
                IsApproved = false
            };

            var createdCandidate = await _candidateRepository.AddAsync(candidate);
            return new CandidateDto
            {
                CandidateId = createdCandidate.CandidateId,
                StudentId = createdCandidate.StudentId,
                ElectionId = createdCandidate.ElectionId,
                Position = createdCandidate.Position,
                Manifesto = createdCandidate.Manifesto,
                Slogan = createdCandidate.Slogan,
                CandidateImagePath = createdCandidate.CandidateImagePath,
                IsApproved = createdCandidate.IsApproved,
                VoteCount = createdCandidate.VoteCount
            };
        }

        public async Task<bool> ApproveCandidateAsync(int candidateId)
        {
            var candidate = await _candidateRepository.GetByIdAsync(candidateId);
            if (candidate == null) return false;

            var election = await _electionRepository.GetByIdAsync(candidate.ElectionId);
            if (election == null)
                throw new InvalidOperationException("Election not found.");

            // Check if we're in the approval period (after registration ends, before voting starts)
            var now = DateTime.Now;
            if (now <= election.RegistrationEnd)
                throw new InvalidOperationException("Cannot approve candidates during registration period. Wait until registration ends.");
            
            if (now >= election.StartDate)
                throw new InvalidOperationException("Cannot approve candidates after voting has started.");

            candidate.IsApproved = true;
            await _candidateRepository.UpdateAsync(candidate);
            return true;
        }

        public async Task<bool> RejectCandidateAsync(int candidateId)
        {
            var candidate = await _candidateRepository.GetByIdAsync(candidateId);
            if (candidate == null) return false;

            var election = await _electionRepository.GetByIdAsync(candidate.ElectionId);
            if (election == null)
                throw new InvalidOperationException("Election not found.");

            // Check if we're in the approval period (after registration ends, before voting starts)
            var now = DateTime.Now;
            if (now <= election.RegistrationEnd)
                throw new InvalidOperationException("Cannot reject candidates during registration period. Wait until registration ends.");
            
            if (now >= election.StartDate)
                throw new InvalidOperationException("Cannot reject candidates after voting has started.");

            candidate.IsRejected = true;
            await _candidateRepository.UpdateAsync(candidate);
            return true;
        }

        public async Task<List<CandidateDto>> GetCandidatesByElectionAsync(int electionId)
        {
            var election = await _electionRepository.GetByIdAsync(electionId);
            if (election == null)
            {
                throw new InvalidOperationException("Election not found.");
            }

            var candidates = await _candidateRepository.GetByElectionIdAsync(electionId);
            // Return only approved candidates - filtering will be handled by the controller based on user role
            var approvedCandidates = candidates.Where(c => c.IsApproved).ToList();
            
            return approvedCandidates.Select(c => new CandidateDto
            {
                CandidateId = c.CandidateId,
                StudentId = c.StudentId,
                ElectionId = c.ElectionId,
                Position = c.Position ?? c.Election?.Position ?? "Unknown",
                Manifesto = c.Manifesto ?? "No manifesto provided",
                Slogan = c.Slogan,
                CandidateImagePath = c.CandidateImagePath,
                IsApproved = c.IsApproved,
                VoteCount = c.VoteCount,
                StudentName = c.Student?.User?.UserName,
                CollegeId = c.Student?.CollegeId,
                ElectionTitle = c.Election?.Title
            }).ToList();
        }

        public async Task<List<CandidateDto>> GetAllCandidatesByElectionAsync(int electionId)
        {
            var election = await _electionRepository.GetByIdAsync(electionId);
            if (election == null)
            {
                throw new InvalidOperationException("Election not found.");
            }

            var candidates = await _candidateRepository.GetByElectionIdAsync(electionId);
            // Return ALL candidates (approved and pending) for admin monitoring
            
            return candidates.Select(c => new CandidateDto
            {
                CandidateId = c.CandidateId,
                StudentId = c.StudentId,
                ElectionId = c.ElectionId,
                Position = c.Position ?? c.Election?.Position ?? "Unknown",
                Manifesto = c.Manifesto ?? "No manifesto provided",
                Slogan = c.Slogan,
                CandidateImagePath = c.CandidateImagePath,
                IsApproved = c.IsApproved,
                VoteCount = c.VoteCount,
                StudentName = c.Student?.User?.UserName,
                CollegeId = c.Student?.CollegeId,
                ElectionTitle = c.Election?.Title
            }).ToList();
        }

        public async Task<List<CandidateDto>> GetPendingApprovalsAsync(string? search = null)
        {
            var candidates = await _candidateRepository.GetPendingApprovalsAsync();
            
            // Apply search filter if provided
            if (!string.IsNullOrWhiteSpace(search))
            {
                candidates = candidates.Where(c => 
                    (c.Student?.User?.UserName?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (c.Student?.CollegeId?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (c.Election?.Title?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (c.Election?.Position?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false)
                ).ToList();
            }
            

            
            return candidates.Select(c => new CandidateDto
            {
                CandidateId = c.CandidateId,
                StudentId = c.StudentId,
                ElectionId = c.ElectionId,
                Position = c.Position ?? c.Election?.Position ?? "Unknown",
                Manifesto = c.Manifesto ?? "No manifesto provided",
                Slogan = c.Slogan,
                CandidateImagePath = c.CandidateImagePath,
                IsApproved = c.IsApproved,
                IsRejected = c.IsRejected,
                VoteCount = c.VoteCount,
                StudentName = c.Student?.User?.UserName,
                CollegeId = c.Student?.CollegeId,
                ElectionTitle = c.Election?.Title,
                Department = c.Student?.Department.ToString(),
                Year = c.Student?.Year.ToString()
            }).ToList();
        }

        public async Task<object> GetRegistrationStatusAsync(int studentId)
        {
            var existingRegistration = await _candidateRepository.GetByStudentIdAsync(studentId);
            
            if (existingRegistration == null)
            {
                return new { IsRegistered = false, CanRegister = true };
            }

            return new 
            { 
                IsRegistered = true, 
                CanRegister = false,
                ElectionId = existingRegistration.ElectionId,
                ElectionTitle = existingRegistration.Election?.Title,
                Position = existingRegistration.Election?.Position,
                IsApproved = existingRegistration.IsApproved
            };
        }

        public async Task<bool> IsRegisteredForElectionAsync(int studentId, int electionId)
        {
            var candidate = await _candidateRepository.GetByStudentAndElectionAsync(studentId, electionId);
            return candidate != null;
        }

        public async Task<List<CandidateDto>> GetApprovalHistoryAsync(string? search = null, int? electionId = null, bool? isApproved = null)
        {
            var candidates = await _candidateRepository.GetAllCandidatesAsync();
            
            // Only show candidates that have been explicitly approved or rejected
            candidates = candidates.Where(c => c.IsApproved || c.IsRejected).ToList();
            
            // Apply filters
            if (electionId.HasValue)
            {
                candidates = candidates.Where(c => c.ElectionId == electionId.Value).ToList();
            }
            
            if (isApproved.HasValue)
            {
                candidates = candidates.Where(c => c.IsApproved == isApproved.Value).ToList();
            }
            
            if (!string.IsNullOrWhiteSpace(search))
            {
                candidates = candidates.Where(c => 
                    (c.Student?.User?.UserName?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (c.Student?.CollegeId?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (c.Election?.Title?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (c.Election?.Position?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false)
                ).ToList();
            }
            
            return candidates.Select(c => new CandidateDto
            {
                CandidateId = c.CandidateId,
                StudentId = c.StudentId,
                ElectionId = c.ElectionId,
                Position = c.Position ?? c.Election?.Position ?? "Unknown",
                Manifesto = c.Manifesto ?? "No manifesto provided",
                Slogan = c.Slogan,
                CandidateImagePath = c.CandidateImagePath,
                IsApproved = c.IsApproved,
                IsRejected = c.IsRejected,
                VoteCount = c.VoteCount,
                StudentName = c.Student?.User?.UserName,
                CollegeId = c.Student?.CollegeId,
                ElectionTitle = c.Election?.Title,
                Department = c.Student?.Department.ToString(),
                Year = c.Student?.Year.ToString()
            }).OrderByDescending(c => c.CandidateId).ToList();
        }
    }
}