using Signup_form.Constants;
using Signup_form.DTOs;
using Signup_form.Models;

namespace Signup_form.Repositories.Interfaces
{
    public interface IUserRepository
    {
        Task<SpResponseDto?> EmailExistsAsync(string email);
        Task<SpResponseDto> AddUserAsync(User user);
        Task<User?> GetUserByEmailAsync(string email);
        Task<User?> GetUserByIdAsync(int id);
    }
}
