using System.Text.RegularExpressions;
using System.Threading.Tasks;
using UserManagement.Application.Abstractions;
using UserManagement.Application.Common;
using UserManagement.Application.DTOs;

namespace UserManagement.Application.Validators
{
    public class NameValidator : IValidator<RegisterUserRequestDto>
    {
        private static readonly Regex NameRegex = new Regex(@"^[a-zA-Z\s\-']{2,50}$", RegexOptions.Compiled);

        public Task<Result> ValidateAsync(RegisterUserRequestDto request)
        {
            if (!NameRegex.IsMatch(request.FirstName)) 
                return Task.FromResult(Result.Failure("INVALID_FIRST_NAME", "First name must be 2-50 characters and contain only letters, spaces, hyphens, or apostrophes."));
            
            if (!NameRegex.IsMatch(request.LastName)) 
                return Task.FromResult(Result.Failure("INVALID_LAST_NAME", "Last name must be 2-50 characters and contain only letters, spaces, hyphens, or apostrophes."));

            return Task.FromResult(Result.Success());
        }
    }
}
