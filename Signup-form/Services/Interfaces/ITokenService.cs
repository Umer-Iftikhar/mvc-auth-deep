using Signup_form.DTOs;
using Signup_form.Models;

namespace Signup_form.Services.Interfaces
{
    public interface ITokenService
    {
        public string GenerateToken(LoginResponseDto user);
    }
}
