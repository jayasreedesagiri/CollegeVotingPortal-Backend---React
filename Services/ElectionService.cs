using College_Voting_Portal.DTOs;
using College_Voting_Portal.ServiceInterface;
using College_Voting_Portal.RepositoryInterface;
using College_Voting_Portal.Models;
using College_Voting_Portal.Enum;
using AutoMapper;

namespace College_Voting_Portal.Services
{
    public class ElectionService : IElectionService
    {
        private readonly IElectionRepository _electionRepository;
        private readonly IMapper _mapper;

        public ElectionService(IElectionRepository electionRepository, IMapper mapper)
        {
            _electionRepository = electionRepository;
            _mapper = mapper;
        }

        public async Task<ElectionDto> CreateElectionAsync(CreateElectionDto createElectionDto, int adminId)
        {
            var election = _mapper.Map<Election>(createElectionDto);
            election.CreatedBy = adminId;
            election.IsActive = true;

            var createdElection = await _electionRepository.AddAsync(election);
            return _mapper.Map<ElectionDto>(createdElection);
        }

        public async Task<List<ElectionDto>> GetActiveElectionsAsync()
        {
            var elections = await _electionRepository.GetActiveAsync();
            return _mapper.Map<List<ElectionDto>>(elections);
        }

        public async Task<List<ElectionDto>> GetActiveElectionsByDepartmentAsync(Department department)
        {
            var elections = await _electionRepository.GetActiveByDepartmentAsync(department);
            return _mapper.Map<List<ElectionDto>>(elections);
        }

        public async Task<ElectionDto?> GetElectionByIdAsync(int electionId)
        {
            var election = await _electionRepository.GetByIdAsync(electionId);
            if (election == null) return null;

            return _mapper.Map<ElectionDto>(election);
        }

        public async Task<bool> IsRegistrationOpenAsync(int electionId)
        {
            var election = await _electionRepository.GetByIdAsync(electionId);
            if (election == null) return false;

            var now = DateTime.Now;
            return now >= election.RegistrationStart && now <= election.RegistrationEnd;
        }

        public async Task<bool> IsVotingActiveAsync(int electionId)
        {
            var election = await _electionRepository.GetByIdAsync(electionId);
            if (election == null) return false;

            var now = DateTime.Now;
            return now >= election.StartDate && now <= election.EndDate;
        }

        public async Task<List<ElectionDto>> GetUpcomingElectionsAsync()
        {
            var elections = await _electionRepository.GetUpcomingAsync();
            return _mapper.Map<List<ElectionDto>>(elections);
        }

        public async Task<List<ElectionDto>> GetUpcomingElectionsByDepartmentAsync(Department department)
        {
            var elections = await _electionRepository.GetUpcomingByDepartmentAsync(department);
            return _mapper.Map<List<ElectionDto>>(elections);
        }

        public async Task<List<ElectionDto>> GetCompletedElectionsAsync()
        {
            var elections = await _electionRepository.GetCompletedAsync();
            return _mapper.Map<List<ElectionDto>>(elections);
        }

        public async Task<List<ElectionDto>> GetCompletedElectionsWithDeclaredResultsAsync(Department department)
        {
            var elections = await _electionRepository.GetCompletedByDepartmentAsync(department);
            var completedDtos = _mapper.Map<List<ElectionDto>>(elections)
                .Where(e => e.ResultsDeclared == true)
                .ToList();
            return completedDtos;
        }

        public async Task<object> GetAdminDashboardAsync(string? search = null, string? status = null, string? department = null)
        {
            // If filters are applied, use filtered results
            if (!string.IsNullOrWhiteSpace(search) || (!string.IsNullOrWhiteSpace(status) && status != "all") || (!string.IsNullOrWhiteSpace(department) && department != "all"))
            {
                var filteredElections = await _electionRepository.GetFilteredElectionsAsync(search, status, department);
                var filteredElectionDtos = _mapper.Map<List<ElectionDto>>(filteredElections);
                
                var now = DateTime.Now;
                var active = filteredElectionDtos.Where(e => now >= e.StartDate && now <= e.EndDate).ToList();
                var upcoming = filteredElectionDtos.Where(e => now < e.StartDate).ToList();
                var completed = filteredElectionDtos.Where(e => now > e.EndDate).ToList();
                
                return new
                {
                    ActiveElections = active,
                    UpcomingElections = upcoming,
                    CompletedElections = completed,
                    TotalElections = filteredElectionDtos.Count,
                    IsFiltered = true
                };
            }
            
            // Default behavior without filters
            var activeElections = await GetActiveElectionsAsync();
            var upcomingElections = await GetUpcomingElectionsAsync();
            var completedElections = await GetCompletedElectionsAsync();
            
            return new
            {
                ActiveElections = activeElections,
                UpcomingElections = upcomingElections,
                CompletedElections = completedElections,
                TotalElections = activeElections.Count + upcomingElections.Count + completedElections.Count,
                IsFiltered = false
            };
        }

        public async Task<object> GetStudentDashboardAsync(Department department)
        {
            var active = await GetActiveElectionsByDepartmentAsync(department);
            var upcoming = await GetUpcomingElectionsByDepartmentAsync(department);
            var completed = await _electionRepository.GetCompletedByDepartmentAsync(department);
            var completedDtos = _mapper.Map<List<ElectionDto>>(completed)
                .Where(e => e.ResultsDeclared == true) // Only show elections with declared results
                .ToList();
            
            return new
            {
                OngoingElections = active,
                UpcomingElections = upcoming,
                CompletedElections = completedDtos
            };
        }

        public async Task<object?> GetElectionResultsAsync(int electionId)
        {
            var election = await _electionRepository.GetByIdAsync(electionId);
            if (election == null) return null;
            
            return new
            {
                ElectionId = electionId,
                Title = election.Title,
                Position = election.Position,
                Department = election.Department,
                Status = election.ElectionStatus,
                ResultsDeclared = election.ResultsDeclared
            };
        }

        public async Task<object?> GetVoteMonitoringAsync(int electionId)
        {
            var election = await _electionRepository.GetByIdAsync(electionId);
            if (election == null) return null;

            return new
            {
                ElectionId = electionId,
                Title = election.Title,
                VotedStudents = new List<object>(), // List of students who voted
                CandidateVoteCounts = new List<object>(), // Vote count per candidate
                TotalVotes = 0,
                ResultsDeclared = election.ResultsDeclared
            };
        }

        public async Task<bool> DeclareResultsAsync(int electionId)
        {
            var election = await _electionRepository.GetByIdAsync(electionId);
            if (election == null || election.ResultsDeclared) return false;

            election.ResultsDeclared = true;
            await _electionRepository.UpdateAsync(election);
            return true;
        }

        public async Task<ElectionDto> UpdateElectionAsync(int electionId, UpdateElectionDto updateElectionDto)
        {
            var election = await _electionRepository.GetByIdAsync(electionId);
            if (election == null)
                throw new InvalidOperationException("Election not found.");

            // Prevent updates if voting has started
            if (DateTime.Now >= election.StartDate)
                throw new InvalidOperationException("Cannot update election after voting has started.");

            // Update election properties
            election.Title = updateElectionDto.Title;
            election.Position = updateElectionDto.Position;
            election.Department = updateElectionDto.Department;
            election.StartDate = updateElectionDto.StartDate;
            election.EndDate = updateElectionDto.EndDate;
            election.RegistrationStart = updateElectionDto.RegistrationStart;
            election.RegistrationEnd = updateElectionDto.RegistrationEnd;
            election.IsActive = updateElectionDto.IsActive;
            election.ElectionStatus = updateElectionDto.ElectionStatus;

            var updatedElection = await _electionRepository.UpdateAsync(election);
            return _mapper.Map<ElectionDto>(updatedElection);
        }

        public async Task<bool> DeleteElectionAsync(int electionId)
        {
            var election = await _electionRepository.GetByIdAsync(electionId);
            if (election == null) return false;

            // Prevent deletion if voting has started or completed
            if (DateTime.Now >= election.StartDate)
                throw new InvalidOperationException("Cannot delete election after voting has started.");

            // Check if there are registered candidates
            // This would need candidate repository to check
            // For now, allow deletion of upcoming elections only

            return await _electionRepository.DeleteAsync(electionId);
        }
    }
}