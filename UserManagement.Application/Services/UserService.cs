using System;
using System.Threading.Tasks;
using UserManagement.Application.Abstractions;
using UserManagement.Application.Common;
using UserManagement.Application.DTOs;
using UserManagement.Domain.Entities;

namespace UserManagement.Application.Services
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

        public async Task<Result<UserResponseDto>> RegisterUserAsync(RegisterUserRequestDto request)
        {
            // 1. Normalization
            string normalizedEmail = request.Email.Trim().ToLower();
            string? normalizedPhone = string.IsNullOrWhiteSpace(request.PhoneNumber) 
                ? null 
                : NormalizePhoneNumber(request.PhoneNumber);

            // 2. Uniqueness Checks
            if (await _userRepository.ExistsByEmailAsync(normalizedEmail))
            {
                return Result<UserResponseDto>.Failure("IDENTITY_ALREADY_EXISTS", "The email address is already registered or associated with a deleted account.");
            }

            if (normalizedPhone != null && await _userRepository.ExistsByPhoneAsync(normalizedPhone))
            {
                return Result<UserResponseDto>.Failure("IDENTITY_ALREADY_EXISTS", "The phone number is already registered or associated with a deleted account.");
            }

            // 3. Validation Rules
            var validationResult = ValidateRequest(request, normalizedEmail, normalizedPhone);
            if (!validationResult.IsSuccess)
            {
                return Result<UserResponseDto>.Failure(validationResult.ErrorCode!, validationResult.Message!);
            }

            // 4. Map to Domain Entity & Apply Business Logic
            var user = new User
            {
                Id = Guid.NewGuid(),
                Email = normalizedEmail,
                PhoneNumber = normalizedPhone,
                DisplayName = request.DisplayName,
                FirstName = request.FirstName,
                LastName = request.LastName,
                DateOfBirth = request.DateOfBirth,
                PasswordHash = _passwordHasher.HashPassword(request.Password),
                CreatedAt = DateTime.UtcNow
            };

            // 5. Persist
            await _userRepository.AddAsync(user);

            // 6. Map to Response DTO
            var response = new UserResponseDto
            {
                Id = user.Id,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                DisplayName = user.DisplayName,
                FirstName = user.FirstName,
                LastName = user.LastName,
                DateOfBirth = user.DateOfBirth,
                CreatedAt = user.CreatedAt
            };

            return Result<UserResponseDto>.Success(response);
        }

        private string NormalizePhoneNumber(string phone)
        {
            // Simple normalization for Bangladesh (E.164)
            // Example: 01711111111 -> +8801711111111
            string clean = new string(phone.Where(char.IsDigit).ToArray());
            if (clean.StartsWith("880")) return "+" + clean;
            if (clean.StartsWith("0")) return "+88" + clean;
            return "+" + clean;
        }

        private Result ValidateRequest(RegisterUserRequestDto request, string normalizedEmail, string? normalizedPhone)
        {
            // Name validation (2-50 chars, letters, spaces, hyphen, apostrophe)
            var nameRegex = new System.Text.RegularExpressions.Regex(@"^[a-zA-Z\s\-']{2,50}$");
            if (!nameRegex.IsMatch(request.FirstName)) return Result.Failure("INVALID_FIRST_NAME", "First name must be 2-50 characters and contain only letters, spaces, hyphens, or apostrophes.");
            if (!nameRegex.IsMatch(request.LastName)) return Result.Failure("INVALID_LAST_NAME", "Last name must be 2-50 characters and contain only letters, spaces, hyphens, or apostrophes.");

            // Password policy
            if (request.Password.Length < 10) return Result.Failure("WEAK_PASSWORD", "Password must be at least 10 characters long.");
            
            bool hasUpper = request.Password.Any(char.IsUpper);
            bool hasLower = request.Password.Any(char.IsLower);
            bool hasDigit = request.Password.Any(char.IsDigit);
            bool hasSpecial = request.Password.Any(c => !char.IsLetterOrDigit(c));
            if (!hasUpper || !hasLower || !hasDigit || !hasSpecial)
            {
                return Result.Failure("WEAK_PASSWORD", "Password must include uppercase, lowercase, number, and special character.");
            }

            // Must not contain email prefix or mobile substring
            string emailPrefix = normalizedEmail.Split('@')[0];
            if (request.Password.Contains(emailPrefix, StringComparison.OrdinalIgnoreCase)) return Result.Failure("WEAK_PASSWORD", "Password must not contain part of your email.");
            
            if (normalizedPhone != null)
            {
                string phoneSuffix = normalizedPhone.Length > 6 ? normalizedPhone[^6..] : normalizedPhone;
                if (request.Password.Contains(phoneSuffix)) return Result.Failure("WEAK_PASSWORD", "Password must not contain digits from your phone number.");
            }

            // Known weak passwords (minimal list for demo)
            var weakPasswords = new[] { "Password123!", "Qwerty12345!", "1234567890" };
            if (weakPasswords.Contains(request.Password)) return Result.Failure("WEAK_PASSWORD", "Password is in a common weak-password list.");

            // Age validation (13+)
            if (request.DateOfBirth.HasValue)
            {
                var age = DateTime.UtcNow.Year - request.DateOfBirth.Value.Year;
                if (request.DateOfBirth.Value > DateTime.UtcNow.AddYears(-age)) age--;
                if (age < 13) return Result.Failure("AGE_POLICY_VIOLATION", "Users must be at least 13 years old.");
            }

            return Result.Success();
        }
    }
}
