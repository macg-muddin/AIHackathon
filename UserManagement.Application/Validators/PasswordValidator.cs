using System;
using System.Linq;
using System.Threading.Tasks;
using UserManagement.Application.Abstractions;
using UserManagement.Application.Common;
using UserManagement.Application.DTOs;

namespace UserManagement.Application.Validators
{
    public class PasswordValidator : IValidator<RegisterUserRequestDto>
    {
        private static readonly string[] WeakPasswords = { "Password123!", "Qwerty12345!", "1234567890" };

        public Task<Result> ValidateAsync(RegisterUserRequestDto request)
        {
            if (request.Password.Length < 10) 
                return Task.FromResult(Result.Failure("WEAK_PASSWORD", "Password must be at least 10 characters long."));
            
            bool hasUpper = request.Password.Any(char.IsUpper);
            bool hasLower = request.Password.Any(char.IsLower);
            bool hasDigit = request.Password.Any(char.IsDigit);
            bool hasSpecial = request.Password.Any(c => !char.IsLetterOrDigit(c));

            if (!hasUpper || !hasLower || !hasDigit || !hasSpecial)
            {
                return Task.FromResult(Result.Failure("WEAK_PASSWORD", "Password must include uppercase, lowercase, number, and special character."));
            }

            // Must not contain email prefix or mobile substring
            string normalizedEmail = request.Email.Trim().ToLower();
            string emailPrefix = normalizedEmail.Split('@')[0];
            if (request.Password.Contains(emailPrefix, StringComparison.OrdinalIgnoreCase)) 
                return Task.FromResult(Result.Failure("WEAK_PASSWORD", "Password must not contain part of your email."));
            
            if (!string.IsNullOrWhiteSpace(request.PhoneNumber))
            {
                string cleanStep = new string(request.PhoneNumber.Where(char.IsDigit).ToArray());
                string phoneSuffix = cleanStep.Length > 6 ? cleanStep[^6..] : cleanStep;
                if (request.Password.Contains(phoneSuffix)) 
                    return Task.FromResult(Result.Failure("WEAK_PASSWORD", "Password must not contain digits from your phone number."));
            }

            if (WeakPasswords.Contains(request.Password)) 
                return Task.FromResult(Result.Failure("WEAK_PASSWORD", "Password is in a common weak-password list."));

            return Task.FromResult(Result.Success());
        }
    }
}
