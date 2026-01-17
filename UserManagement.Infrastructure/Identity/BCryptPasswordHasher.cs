using UserManagement.Application.Abstractions;
using BC = BCrypt.Net.BCrypt;

namespace UserManagement.Infrastructure.Identity
{
    public class BCryptPasswordHasher : IPasswordHasher
    {
        public string HashPassword(string password)
        {
            return BC.HashPassword(password);
        }

        public bool VerifyPassword(string password, string hash)
        {
            return BC.Verify(password, hash);
        }
    }
}
