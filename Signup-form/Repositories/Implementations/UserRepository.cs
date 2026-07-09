using Dapper;
using Signup_form.Constants;
using Signup_form.Data;
using Signup_form.DTOs;
using Signup_form.Models;
using Signup_form.Repositories.Interfaces;
using System.Data;

namespace Signup_form.Repositories.Implementations
{
    public class UserRepository : IUserRepository
    {
        private readonly DapperDbContext _context;
        public UserRepository(DapperDbContext context)
        {
            _context = context;
        }

        public async Task<SpResponseDto> AddUserAsync(User user)
        {
            using var connection = _context.CreateConnection();
            var response = await connection.QuerySingleOrDefaultAsync<SpResponseDto>(StoredProcedures.AddUsers, new { user.Name, user.Email, user.PasswordHash }, commandType: CommandType.StoredProcedure);
            return response!;
        }

        public async Task<SpResponseDto?> EmailExistsAsync(string email)
        {
            using var connection = _context.CreateConnection();
            return await connection.QuerySingleOrDefaultAsync<SpResponseDto?>(StoredProcedures.CheckEmail, new { Email = email }, commandType: CommandType.StoredProcedure);
        }
        public async Task<User?> GetUserByEmailAsync(string email)
        {
            using var connection = _context.CreateConnection();

            return await connection.QuerySingleOrDefaultAsync<User>(StoredProcedures.GetUserByEmail, new { Email = email },commandType: CommandType.StoredProcedure);
        }

        public async Task<User?> GetUserByIdAsync(int id)
        {
            using var connection = _context.CreateConnection();

            return await connection.QuerySingleOrDefaultAsync<User>(StoredProcedures.GetUserById, new  { Id = id },commandType: CommandType.StoredProcedure);
        }
    }
}
