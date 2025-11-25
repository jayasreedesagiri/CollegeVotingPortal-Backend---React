using College_Voting_Portal.DTOs;
using College_Voting_Portal.Models;

namespace College_Voting_Portal.ServiceInterface
{
    public interface IAuthService
    {
        Task<UserDto?> LoginAsync(LoginDto loginDto);
        Task<UserDto> RegisterAsync(CompleteRegistrationDto registrationDto);
        Task<User?> GetUserByEmailAsync(string email);
        Task<bool> FixUserPasswordAsync(string email, string newPassword);
        Task<string> CreateAdminUserAsync();
        string GenerateJwtToken(UserDto user);
    }
}