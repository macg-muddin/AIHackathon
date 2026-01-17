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
        private readonly IEmailService _emailService;
        private readonly System.Collections.Generic.IEnumerable<IValidator<RegisterUserRequestDto>> _registerValidators;
        private readonly System.Collections.Generic.IEnumerable<IValidator<UpdateUserRequestDto>> _updateValidators;
        private readonly System.Collections.Generic.IEnumerable<IValidator<AdminCreateUserRequestDto>> _adminValidators;

        public UserService(
            IUserRepository userRepository,
            IPasswordHasher passwordHasher,
            IEmailService emailService,
            System.Collections.Generic.IEnumerable<IValidator<RegisterUserRequestDto>> registerValidators,
            System.Collections.Generic.IEnumerable<IValidator<UpdateUserRequestDto>> updateValidators,
            System.Collections.Generic.IEnumerable<IValidator<AdminCreateUserRequestDto>> adminValidators)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _emailService = emailService;
            _registerValidators = registerValidators;
            _updateValidators = updateValidators;
            _adminValidators = adminValidators;
        }

        public async Task<Result<UserResponseDto>> RegisterUserAsync(RegisterUserRequestDto request)
        {
            // 1. Normalization
            string normalizedEmail = request.Email.Trim().ToLower();
            string? normalizedPhone = string.IsNullOrWhiteSpace(request.PhoneNumber)
                ? null
                : NormalizePhoneNumber(request.PhoneNumber);

            // 2. Validation using Validators
            foreach (var validator in _registerValidators)
            {
                var validationResult = await validator.ValidateAsync(request);
                if (!validationResult.IsSuccess)
                {
                    return Result<UserResponseDto>.Failure(validationResult.ErrorCode!, validationResult.Message!);
                }
            }

            // 3. Map to Domain Entity & Apply Business Logic
            var user = new User
            {
                Id = Guid.NewGuid(),
                Email = normalizedEmail,
                Username = null,
                PhoneNumber = normalizedPhone,
                DisplayName = request.DisplayName,
                FirstName = request.FirstName,
                LastName = request.LastName,
                DateOfBirth = request.DateOfBirth,
                PasswordHash = _passwordHasher.HashPassword(request.Password),
                CreatedAt = DateTime.UtcNow
            };

            // 4. Persist
            await _userRepository.AddAsync(user);

            // 5. Send Welcome Email (Fail gracefully)
            _ = _emailService.SendWelcomeEmailAsync(user.Email, user.DisplayName ?? user.FirstName);

            // 6. Map to Response DTO
            return Result<UserResponseDto>.Success(MapToResponse(user));
        }

        public async Task<Result<UserResponseDto>> UpdateUserAsync(UpdateUserRequestDto request)
        {
            // 1. Retrieve existing user
            var user = await _userRepository.GetByIdAsync(request.Id);
            if (user == null)
            {
                return Result<UserResponseDto>.Failure("USER_NOT_FOUND", "The specified user does not exist.");
            }

            // 2. Normalization
            string? normalizedPhone = string.IsNullOrWhiteSpace(request.PhoneNumber)
                ? null
                : NormalizePhoneNumber(request.PhoneNumber);

            // 3. Uniqueness check for phone number (if changed)
            if (normalizedPhone != null && normalizedPhone != user.PhoneNumber)
            {
                if (await _userRepository.ExistsByPhoneAsync(normalizedPhone))
                {
                    return Result<UserResponseDto>.Failure("IDENTITY_ALREADY_EXISTS", "The phone number is already registered or associated with a deleted account.");
                }
            }

            // 4. Validation using Validators
            foreach (var validator in _updateValidators)
            {
                var validationResult = await validator.ValidateAsync(request);
                if (!validationResult.IsSuccess)
                {
                    return Result<UserResponseDto>.Failure(validationResult.ErrorCode!, validationResult.Message!);
                }
            }

            // 5. Update Domain Entity
            user.PhoneNumber = normalizedPhone;
            user.DisplayName = request.DisplayName;
            user.FirstName = request.FirstName;
            user.LastName = request.LastName;
            user.DateOfBirth = request.DateOfBirth;
            user.UpdatedAt = DateTime.UtcNow;

            // 6. Persist
            try
            {
                await _userRepository.UpdateAsync(user);
            }
            catch (Exception)
            {
                return Result<UserResponseDto>.Failure("CONCURRENCY_ERROR", "The user was modified by another process. Please reload and try again.");
            }

            // 7. Map to Response DTO
            return Result<UserResponseDto>.Success(MapToResponse(user));
        }

        public async Task<Result<UserResponseDto>> AdminCreateUserAsync(AdminCreateUserRequestDto request)
        {
            // 1. Normalization
            string normalizedEmail = request.Email.Trim().ToLower();
            string normalizedUsername = request.Username.Trim().ToLower();
            string? normalizedPhone = string.IsNullOrWhiteSpace(request.PhoneNumber)
                ? null
                : NormalizePhoneNumber(request.PhoneNumber);

            // 2. Validation using Validators
            foreach (var validator in _adminValidators)
            {
                var validationResult = await validator.ValidateAsync(request);
                if (!validationResult.IsSuccess)
                {
                    return Result<UserResponseDto>.Failure(validationResult.ErrorCode!, validationResult.Message!);
                }
            }

            // 3. Handle Password (Generator if null)
            string? password = request.Password;
            if (string.IsNullOrWhiteSpace(password))
            {
                password = GenerateTemporaryPassword();
            }

            // 4. Role Assignment
            var roles = request.Roles != null && request.Roles.Count > 0
                ? request.Roles
                : new List<string> { "User" };

            // 5. Map to Domain Entity
            var user = new User
            {
                Id = Guid.NewGuid(),
                Email = normalizedEmail,
                Username = normalizedUsername,
                PhoneNumber = normalizedPhone,
                DisplayName = request.DisplayName,
                FirstName = request.FirstName,
                LastName = request.LastName,
                DateOfBirth = request.DateOfBirth,
                PasswordHash = _passwordHasher.HashPassword(password),
                Roles = roles,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            // 6. Persist
            await _userRepository.AddAsync(user);

            // 7. Map to Response DTO
            return Result<UserResponseDto>.Success(MapToResponse(user));
        }

        private string GenerateTemporaryPassword()
        {
            // Simple temporary password generation logic
            return "Temp!" + Guid.NewGuid().ToString("N").Substring(0, 8);
        }

        private UserResponseDto MapToResponse(User user)
        {
            return new UserResponseDto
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
        }

        private string NormalizePhoneNumber(string phone)
        {
            // Simple normalization for Bangladesh (E.164)
            // Example: 01711111111 -> +8801711111111
            string clean = new string(System.Linq.Enumerable.ToArray(System.Linq.Enumerable.Where(phone, char.IsDigit)));
            if (clean.StartsWith("880")) return "+" + clean;
            if (clean.StartsWith("0")) return "+88" + clean;
            return "+" + clean;
        }
    }
}
