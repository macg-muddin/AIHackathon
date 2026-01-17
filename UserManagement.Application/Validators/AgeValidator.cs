using System;
using System.Threading.Tasks;
using UserManagement.Application.Abstractions;
using UserManagement.Application.Common;
using UserManagement.Application.DTOs;

namespace UserManagement.Application.Validators
{
    public class AgeValidator : IValidator<RegisterUserRequestDto>, IValidator<UpdateUserRequestDto>, IValidator<AdminCreateUserRequestDto>
    {
        public Task<Result> ValidateAsync(RegisterUserRequestDto request) => ValidateInternalAsync(request);
        public Task<Result> ValidateAsync(UpdateUserRequestDto request) => ValidateInternalAsync(request);
        public Task<Result> ValidateAsync(AdminCreateUserRequestDto request) => ValidateInternalAsync(request);

        private Task<Result> ValidateInternalAsync(IUserValidationProfile request)
        {
            if (request.DateOfBirth.HasValue)
            {
                var age = DateTime.UtcNow.Year - request.DateOfBirth.Value.Year;
                if (request.DateOfBirth.Value > DateTime.UtcNow.AddYears(-age)) age--;
                if (age < 13)
                    return Task.FromResult(Result.Failure("AGE_POLICY_VIOLATION", "Users must be at least 13 years old."));
            }

            return Task.FromResult(Result.Success());
        }
    }
}
