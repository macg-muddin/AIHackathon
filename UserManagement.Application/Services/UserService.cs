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
        private readonly System.Collections.Generic.IEnumerable<IValidator<RegisterUserRequestDto>> _validators;

        public UserService(
            IUserRepository userRepository, 
            IPasswordHasher passwordHasher,
            System.Collections.Generic.IEnumerable<IValidator<RegisterUserRequestDto>> validators)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _validators = validators;
        }

        public async Task<Result<UserResponseDto>> RegisterUserAsync(RegisterUserRequestDto request)
        {
            // 1. Normalization
            string normalizedEmail = request.Email.Trim().ToLower();
            string? normalizedPhone = string.IsNullOrWhiteSpace(request.PhoneNumber) 
                ? null 
                : NormalizePhoneNumber(request.PhoneNumber);

            // 2. Validation using Validators
            foreach (var validator in _validators)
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

            // 5. Map to Response DTO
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
            string clean = new string(System.Linq.Enumerable.ToArray(System.Linq.Enumerable.Where(phone, char.IsDigit)));
            if (clean.StartsWith("880")) return "+" + clean;
            if (clean.StartsWith("0")) return "+88" + clean;
            return "+" + clean;
        }
    }
}
