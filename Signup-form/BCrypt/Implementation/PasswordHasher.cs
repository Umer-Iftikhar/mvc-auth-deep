
using Signup_form.BCrypt.Interface;

namespace Signup_form.BCrypt.Implementation
{
    public class PasswordHasher : IPasswordHasher
    {
        public string Hash(string password)
        {
            return global::BCrypt.Net.BCrypt.HashPassword(password);
        }

        public bool Verify(string password, string hash)
        {
            return global::BCrypt.Net.BCrypt.Verify(password, hash);
        }
    }
}
