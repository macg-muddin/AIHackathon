using System.Text.RegularExpressions;
using System.Threading.Tasks;
using UserManagement.Application.Abstractions;
using UserManagement.Application.Common;
using UserManagement.Application.DTOs;

namespace UserManagement.Application.Validators
{
    public class UsernameValidator : IValidator<AdminCreateUserRequestDto>
    {
        private static readonly Regex UsernameRegex = new Regex(@"^[a-zA-Z0-9_]{3,20}$", RegexOptions.Compiled);

        public Task<Result> ValidateAsync(AdminCreateUserRequestDto request)
        {
            if (string.IsNullOrWhiteSpace(request.Username) || !UsernameRegex.IsMatch(request.Username))
            {
                return Task.FromResult(Result.Failure("INVALID_USERNAME", "Username must be 3-20 characters and can only contain letters, numbers, and underscores."));
            }

            return Task.FromResult(Result.Success());
        }
    }
}
