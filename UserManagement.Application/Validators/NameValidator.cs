using System.Text.RegularExpressions;
using System.Threading.Tasks;
using UserManagement.Application.Abstractions;
using UserManagement.Application.Common;
using UserManagement.Application.DTOs;

namespace UserManagement.Application.Validators
{
    public class NameValidator : IValidator<RegisterUserRequestDto>, IValidator<UpdateUserRequestDto>, IValidator<AdminCreateUserRequestDto>
    {
        private static readonly Regex NameRegex = new Regex(@"^[a-zA-Z\s\-']{2,50}$", RegexOptions.Compiled);

        public Task<Result> ValidateAsync(RegisterUserRequestDto request) => ValidateInternalAsync(request);
        public Task<Result> ValidateAsync(UpdateUserRequestDto request) => ValidateInternalAsync(request);
        public Task<Result> ValidateAsync(AdminCreateUserRequestDto request) => ValidateInternalAsync(request);

        private Task<Result> ValidateInternalAsync(IUserValidationProfile request)
        {
            if (string.IsNullOrWhiteSpace(request.FirstName) || !NameRegex.IsMatch(request.FirstName))
                return Task.FromResult(Result.Failure("INVALID_FIRST_NAME", "First name must be 2-50 characters and contain only letters, spaces, hyphens, or apostrophes."));

            if (string.IsNullOrWhiteSpace(request.LastName) || !NameRegex.IsMatch(request.LastName))
                return Task.FromResult(Result.Failure("INVALID_LAST_NAME", "Last name must be 2-50 characters and contain only letters, spaces, hyphens, or apostrophes."));

            return Task.FromResult(Result.Success());
        }
    }
}
