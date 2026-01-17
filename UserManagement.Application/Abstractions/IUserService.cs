using System.Threading.Tasks;
using UserManagement.Application.Common;
using UserManagement.Application.DTOs;

namespace UserManagement.Application.Abstractions
{
    public interface IUserService
    {
        Task<Result<UserResponseDto>> RegisterUserAsync(RegisterUserRequestDto request);
        Task<Result<UserResponseDto>> UpdateUserAsync(UpdateUserRequestDto request);
        Task<Result<UserResponseDto>> AdminCreateUserAsync(AdminCreateUserRequestDto request);
    }

    public interface IPasswordHasher
    {
        string HashPassword(string password);
        bool VerifyPassword(string password, string hash);
    }
}
