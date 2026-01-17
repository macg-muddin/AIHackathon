using System;
using System.Linq;
using System.Threading.Tasks;
using UserManagement.Application.Abstractions;
using UserManagement.Application.Common;
using UserManagement.Application.DTOs;

namespace UserManagement.Application.Validators
{
    public class PasswordValidator : IValidator<RegisterUserRequestDto>, IValidator<AdminCreateUserRequestDto>
    {
        private static readonly string[] WeakPasswords = { "Password123!", "1234567890", "Admin@123", "Welcome@123" };

        public Task<Result> ValidateAsync(RegisterUserRequestDto request) => ValidateInternalAsync(request.Password, request.Email, request.PhoneNumber);
        public Task<Result> ValidateAsync(AdminCreateUserRequestDto request) => ValidateInternalAsync(request.Password ?? "", request.Email, request.PhoneNumber);

        private Task<Result> ValidateInternalAsync(string password, string email, string? phoneNumber)
        {
            if (password.Length < 10)
                return Task.FromResult(Result.Failure("WEAK_PASSWORD", "Password must be at least 10 characters long."));

            bool hasUpper = password.Any(char.IsUpper);
            bool hasLower = password.Any(char.IsLower);
            bool hasDigit = password.Any(char.IsDigit);
            bool hasSpecial = password.Any(c => !char.IsLetterOrDigit(c));

            if (!hasUpper || !hasLower || !hasDigit || !hasSpecial)
            {
                return Task.FromResult(Result.Failure("WEAK_PASSWORD", "Password must contain at least one uppercase letter, one lowercase letter, one digit, and one special character."));
            }

            // Proximity check
            var emailPrefix = email.Split('@')[0];
            if (password.Contains(emailPrefix, StringComparison.OrdinalIgnoreCase))
            {
                return Task.FromResult(Result.Failure("WEAK_PASSWORD", "Password cannot contain parts of your email address."));
            }

            if (!string.IsNullOrWhiteSpace(phoneNumber))
            {
                var phoneLast6 = phoneNumber.Length >= 6 ? phoneNumber.Substring(phoneNumber.Length - 6) : phoneNumber;
                if (password.Contains(phoneLast6))
                {
                    return Task.FromResult(Result.Failure("WEAK_PASSWORD", "Password cannot contain parts of your phone number."));
                }
            }

            if (WeakPasswords.Any(wp => wp.Equals(password, StringComparison.OrdinalIgnoreCase)))
            {
                return Task.FromResult(Result.Failure("WEAK_PASSWORD", "The password is too common. Please choose a more secure password."));
            }

            return Task.FromResult(Result.Success());
        }
    }
}
