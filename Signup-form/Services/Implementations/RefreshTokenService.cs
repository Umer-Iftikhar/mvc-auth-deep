using Microsoft.Extensions.Options;
using Signup_form.DTOs;
using Signup_form.Models;
using Signup_form.Repositories.Interfaces;
using Signup_form.Services.Interfaces;
using Signup_form.Settings;
using System.Security.Cryptography;

namespace Signup_form.Services.Implementations
{
    public class RefreshTokenService : IRefreshTokenService
    {
        private readonly IUserRepository _userRepository;
        private readonly IRefreshTokenRepository _refreshTokenRepository;
        private readonly ITokenService _tokenService;
        private readonly JwtConfig _jwtConfig;

        public RefreshTokenService(IUserRepository userRepository, IRefreshTokenRepository refreshTokenRepository, ITokenService tokenService, IOptions<JwtConfig> jwtConfig)
        {
            _userRepository = userRepository;
            _refreshTokenRepository = refreshTokenRepository;
            _tokenService = tokenService;
            _jwtConfig = jwtConfig.Value;
        }
        public async Task<string> GenerateAndSaveAsync(int userId)
        {
            var token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));

            var refreshToken = new RefreshToken
            {
                Token = token,
                UserId = userId,
                ExpiresAt = DateTime.UtcNow.AddDays(_jwtConfig.RefreshTokenExpiryDays)
            };

            var response = await _refreshTokenRepository.SaveRefreshTokenAsync(refreshToken);

            if(response.ResponseCode != 200)
            {
                throw new Exception(response.ResponseMessage);
            }
            
            return token;
        }

        public async Task<(string AccessToken, string RefreshToken)?> ValidateAndRotateAsync(string incomingToken)
        {
            var existingToken = await  _refreshTokenRepository.GetRefreshTokenAsync(incomingToken);

            if (existingToken == null)
            {
                return null;
            }
            
            if(existingToken.IsRevoked)
            {
                return null;
            }

            //Tripwire
            if(existingToken.IsUsed)
            {
                var response = await _refreshTokenRepository.RevokeAllUserTokensAsync(existingToken.UserId);
                if(response.ResponseCode != 200)
                {
                    throw new Exception(response.ResponseMessage);
                }
                return null;
            }

            if (existingToken.ExpiresAt <= DateTime.UtcNow)
            {
                return null;
            }
            
            var newRefreshToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));

            var rotateResponse = await _refreshTokenRepository.RotateRefreshTokenAsync
                (existingToken.Id, newRefreshToken, existingToken.UserId, DateTime.UtcNow.AddDays(_jwtConfig.RefreshTokenExpiryDays));

            if(rotateResponse.ResponseCode != 200)
            {
                throw new Exception(rotateResponse.ResponseMessage);
            }

            var user = await _userRepository.GetUserByIdAsync(existingToken.UserId);

            if (user == null)
            {
                throw new KeyNotFoundException("User not found.");
            }

            var loginResponse = new LoginResponseDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email
            };

            var newAccessToken = _tokenService.GenerateToken(loginResponse);

            return (newAccessToken, newRefreshToken);
        }
        public async Task<RefreshToken?> GetRefreshTokenAsync(string token)
        {
            return await _refreshTokenRepository.GetRefreshTokenAsync(token);
        }

        public async Task RevokeAllUserTokensAsync(int userId)
        {
            var response = await _refreshTokenRepository.RevokeAllUserTokensAsync(userId);

            if (response.ResponseCode != 200)
            {
                throw new Exception(response.ResponseMessage);
            }
        }
    }
}
