using College_Voting_Portal.DTOs;
using College_Voting_Portal.ServiceInterface;
using College_Voting_Portal.RepositoryInterface;
using College_Voting_Portal.Models;
using College_Voting_Portal.Enum;
using AutoMapper;
using System.Linq;

namespace College_Voting_Portal.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _studentRepository;
        private readonly IVoteRepository _voteRepository;
        private readonly IMapper _mapper;

        public StudentService(IStudentRepository studentRepository, IVoteRepository voteRepository, IMapper mapper)
        {
            _studentRepository = studentRepository;
            _voteRepository = voteRepository;
            _mapper = mapper;
        }

        public async Task<StudentDto> CreateStudentAsync(CreateStudentDto createStudentDto)
        {
            // Validate college ID format
            if (!IsValidCollegeId(createStudentDto.CollegeId!, createStudentDto.Department, createStudentDto.Year))
                throw new ArgumentException("Invalid College ID format. Use: CSE1001 (DEPT + YEAR + 3-digit roll number)");

            // Check college ID uniqueness
            var existingStudent = await _studentRepository.GetByCollegeIdAsync(createStudentDto.CollegeId!);
            if (existingStudent != null)
                throw new ArgumentException("College ID already exists");

            var student = _mapper.Map<Student>(createStudentDto);
            var createdStudent = await _studentRepository.AddAsync(student);
            return _mapper.Map<StudentDto>(createdStudent);
        }

        private bool IsValidCollegeId(string collegeId, Department department, Year year)
        {
            if (string.IsNullOrWhiteSpace(collegeId) || collegeId.Length != 7)
                return false;

            // Get department code
            var deptCode = department switch
            {
                Department.CSE => "CSE",
                Department.ECE => "ECE",
                Department.EEE => "EEE",
                Department.MECH => "MECH",
                Department.CIVIL => "CIVIL",
                Department.IT => "IT",
                _ => ""
            };

            // Get year digit
            var yearDigit = year switch
            {
                Year.First => "1",
                Year.Second => "2",
                Year.Third => "3",
                Year.Fourth => "4",
                _ => ""
            };

            // Expected format: DEPTCODE + YEAR + 3-digit roll number
            var expectedPrefix = deptCode + yearDigit;
            
            // Check if college ID starts with expected prefix
            if (!collegeId.StartsWith(expectedPrefix))
                return false;

            // Check if remaining 3 characters are digits (roll number)
            var rollNumber = collegeId.Substring(expectedPrefix.Length);
            return rollNumber.Length == 3 && rollNumber.All(char.IsDigit);
        }

        public async Task<StudentDto?> GetStudentByIdAsync(int studentId)
        {
            var student = await _studentRepository.GetByIdAsync(studentId);
            if (student == null) return null;

            return _mapper.Map<StudentDto>(student);
        }

        public async Task<StudentDto?> GetStudentByUserIdAsync(int userId)
        {
            var student = await _studentRepository.GetByUserIdAsync(userId);
            if (student == null) return null;

            return _mapper.Map<StudentDto>(student);
        }

        public async Task<bool> IsEligibleForCandidacyAsync(int studentId)
        {
            var student = await _studentRepository.GetByIdAsync(studentId);
            return student?.Year == Year.Fourth;
        }

        public async Task<bool> HasVotedAsync(int studentId, int electionId)
        {
            var vote = await _voteRepository.GetByStudentAndElectionAsync(studentId, electionId);
            return vote != null;
        }
    }
}