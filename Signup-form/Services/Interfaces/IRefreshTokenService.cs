using Signup_form.Models;

namespace Signup_form.Services.Interfaces
{
    public interface IRefreshTokenService
    {
        Task<string> GenerateAndSaveAsync(int userId);

        Task<(string AccessToken, string RefreshToken)?> ValidateAndRotateAsync(string incomingToken);
        Task<RefreshToken?> GetRefreshTokenAsync(string token);
        Task RevokeAllUserTokensAsync(int userId);
    }
}
