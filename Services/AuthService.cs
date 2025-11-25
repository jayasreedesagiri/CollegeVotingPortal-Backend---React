using College_Voting_Portal.DTOs;
using College_Voting_Portal.ServiceInterface;
using College_Voting_Portal.RepositoryInterface;
using College_Voting_Portal.Models;
using College_Voting_Portal.Enum;
using System.Text.RegularExpressions;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using AutoMapper;
using System.Linq;

namespace College_Voting_Portal.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IStudentRepository _studentRepository;
        private readonly IConfiguration _configuration;
        private readonly IMapper _mapper;

        public AuthService(IUserRepository userRepository, IStudentRepository studentRepository, IConfiguration configuration, IMapper mapper)
        {
            _userRepository = userRepository;
            _studentRepository = studentRepository;
            _configuration = configuration;
            _mapper = mapper;
        }

        public async Task<UserDto?> LoginAsync(LoginDto loginDto)
        {
            var user = await _userRepository.GetByEmailAsync(loginDto.Email!);
            if (user == null || string.IsNullOrEmpty(user.PasswordHash))
                return null;

            try
            {
                if (!BCrypt.Net.BCrypt.Verify(loginDto.Password, user.PasswordHash))
                    return null;
            }
            catch (BCrypt.Net.SaltParseException)
            {
                // Invalid hash format - return null to indicate login failure
                return null;
            }

            return _mapper.Map<UserDto>(user);
        }

        public async Task<UserDto> RegisterAsync(CompleteRegistrationDto registrationDto)
        {
            // Validate college email
            var emailPattern = @"^[a-zA-Z0-9._%+-]+@college\.edu$";
            if (!Regex.IsMatch(registrationDto.Email!, emailPattern))
                throw new ArgumentException("Students must use college email (@college.edu)");

            // Check email uniqueness
            var existingUser = await _userRepository.GetByEmailAsync(registrationDto.Email!);
            if (existingUser != null)
                throw new ArgumentException("Email already exists");

            // Validate college ID format
            if (!IsValidCollegeId(registrationDto.CollegeId!, registrationDto.Department, registrationDto.Year))
                throw new ArgumentException("Invalid College ID format. Use: CSE1001 (DEPT + YEAR + 3-digit roll number)");

            // Check college ID uniqueness
            var existingStudent = await _studentRepository.GetByCollegeIdAsync(registrationDto.CollegeId!);
            if (existingStudent != null)
                throw new ArgumentException("College ID already exists");

            // Create user
            var user = new User
            {
                UserName = registrationDto.UserName,
                Email = registrationDto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(registrationDto.Password),
                Role = UserRole.Student
            };

            var createdUser = await _userRepository.AddAsync(user);

            // Create student profile
            var student = new Student
            {
                UserId = createdUser.UserId,
                CollegeId = registrationDto.CollegeId,
                Department = registrationDto.Department,
                Year = registrationDto.Year,
                ProfileImagePath = registrationDto.ProfileImagePath
            };

            await _studentRepository.AddAsync(student);

            return _mapper.Map<UserDto>(createdUser);
        }

        public async Task<User?> GetUserByEmailAsync(string email)
        {
            return await _userRepository.GetByEmailAsync(email);
        }

        public async Task<bool> FixUserPasswordAsync(string email, string newPassword)
        {
            var user = await _userRepository.GetByEmailAsync(email);
            if (user == null) return false;
            
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
            await _userRepository.UpdateAsync(user);
            return true;
        }

        public async Task<string> CreateAdminUserAsync()
        {
            var existingAdmin = await _userRepository.GetByEmailAsync("admin@college.edu");
            if (existingAdmin != null)
            {
                existingAdmin.PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin");
                await _userRepository.UpdateAsync(existingAdmin);
                return "Admin password reset to 'admin'";
            }
            
            var admin = new User
            {
                UserName = "Administrator",
                Email = "admin@college.edu",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin"),
                Role = UserRole.Admin
            };
            
            await _userRepository.AddAsync(admin);
            return "Admin user created with password 'admin'";
        }

        public string GenerateJwtToken(UserDto user)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Name, user.UserName!),
                new Claim(ClaimTypes.Email, user.Email!),
                new Claim(ClaimTypes.Role, user.Role.ToString())
            };

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(24),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private bool IsValidCollegeId(string collegeId, Department department, Year year)
        {
            if (string.IsNullOrWhiteSpace(collegeId) || collegeId.Length != 7)
                return false;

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

            var yearDigit = year switch
            {
                Year.First => "1",
                Year.Second => "2",
                Year.Third => "3",
                Year.Fourth => "4",
                _ => ""
            };

            var expectedPrefix = deptCode + yearDigit;
            
            if (!collegeId.StartsWith(expectedPrefix))
                return false;

            var rollNumber = collegeId.Substring(expectedPrefix.Length);
            return rollNumber.Length == 3 && rollNumber.All(char.IsDigit);
        }
    }
}