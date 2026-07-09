using Signup_form.DTOs;
using Signup_form.Models;

namespace Signup_form.Repositories.Interfaces
{
    public interface IRefreshTokenRepository
    {
        Task<SpResponseDto> SaveRefreshTokenAsync(RefreshToken token);                                                       // login
        Task<RefreshToken?> GetRefreshTokenAsync(string token);                                                              // validate
        Task<SpResponseDto> RotateRefreshTokenAsync(int oldTokenId, string newToken, int userId, DateTime expiresAt);        // rotate
        Task<SpResponseDto> RevokeAllUserTokensAsync(int userId);                                                            // tripwire + logout
    }
}
