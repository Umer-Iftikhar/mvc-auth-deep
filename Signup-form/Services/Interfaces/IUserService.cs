using Microsoft.AspNetCore.Identity.Data;
using Signup_form.DTOs;
using Signup_form.Models;

namespace Signup_form.Services.Interfaces
{
    public interface IUserService
    {
        Task RegisterUserAsync(CreateUserRequest request);
        Task<LoginResponseDto?> LoginAsync(LoginRequestDTO request);
    }
}
