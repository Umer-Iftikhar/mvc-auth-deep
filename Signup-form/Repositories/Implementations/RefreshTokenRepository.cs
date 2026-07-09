using Dapper;
using Signup_form.Constants;
using Signup_form.Data;
using Signup_form.DTOs;
using Signup_form.Models;
using Signup_form.Repositories.Interfaces;
using System.Data;

namespace Signup_form.Repositories.Implementations
{
    public class RefreshTokenRepository : IRefreshTokenRepository
    {
        private readonly DapperDbContext _context;

        public RefreshTokenRepository(DapperDbContext context)
        {
            _context = context;
        }

        public async Task<SpResponseDto> SaveRefreshTokenAsync(RefreshToken refreshToken)
        {
            using var connection = _context.CreateConnection();
             
            var response = await connection.QuerySingleOrDefaultAsync<SpResponseDto>(StoredProcedures.SaveRefreshToken, 
                new { refreshToken.Token, refreshToken.UserId, refreshToken.ExpiresAt }, commandType: CommandType.StoredProcedure);
            return response!;
        }

        public async Task<RefreshToken?> GetRefreshTokenAsync(string token)
        {
            using var connection = _context.CreateConnection();
            return await connection.QuerySingleOrDefaultAsync<RefreshToken>(StoredProcedures.GetRefreshToken,new { Token = token },commandType: CommandType.StoredProcedure);
        }

        public async Task<SpResponseDto> RotateRefreshTokenAsync(int oldTokenId, string newToken, int userId, DateTime expiresAt)
        {
            using var connection = _context.CreateConnection();
            var response = await connection.QuerySingleOrDefaultAsync<SpResponseDto>(StoredProcedures.RotateRefreshToken,
                new { OldTokenId = oldTokenId, NewToken = newToken, UserId = userId, ExpiresAt = expiresAt }, commandType: CommandType.StoredProcedure);

            return response!;
        }

        public async Task<SpResponseDto> RevokeAllUserTokensAsync(int userId)
        {
            using var connection = _context.CreateConnection();
            var response = await connection.QuerySingleOrDefaultAsync<SpResponseDto>(StoredProcedures.RevokeAllUserTokens, new { UserId = userId }, commandType: CommandType.StoredProcedure);

            return response!;
        }

    }
}
