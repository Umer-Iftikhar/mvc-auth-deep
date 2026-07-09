using Signup_form.BCrypt.Interface;
using Signup_form.DTOs;
using Signup_form.Exceptions;
using Signup_form.Models;
using Signup_form.Repositories.Interfaces;
using Signup_form.Services.Interfaces;

namespace Signup_form.Services.Implementations
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;

        public UserService(IUserRepository userRepository, IPasswordHasher passwordHasher)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
        }

        public async Task RegisterUserAsync(CreateUserRequest request)
        {
            var mailResponse = await _userRepository.EmailExistsAsync(request.Email);
            
            switch(mailResponse!.ResponseCode)
            {
                case 200:
                    break;

                case 409:
                    throw new InvalidOperationException("Email already exists.");

                default:
                    throw new DatabaseOperationException(mailResponse.ResponseMessage);
            }
        
            var user = new User
            {
                Name = request.Name,
                Email = request.Email,
                PasswordHash = _passwordHasher.Hash(request.Password)
            };

            var response = await _userRepository.AddUserAsync(user);

            if(response.ResponseCode != 200)
            {
                throw new DatabaseOperationException("Unable to register user.");
            }
        }

        public async Task<LoginResponseDto?> LoginAsync(LoginRequestDTO request)
        {
            
            var user = await _userRepository.GetUserByEmailAsync(request.Email);

            if (user == null)
            {
                return null;
            }

            if (!user.IsActive || user.IsDeleted)
            {
                return null;
            }

            bool isValidPassword = _passwordHasher.Verify(request.Password,user.PasswordHash);

            if (!isValidPassword)
            {
                return null;
            }

            return new LoginResponseDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                // Role = user.Role
            };
        }
    }
}
