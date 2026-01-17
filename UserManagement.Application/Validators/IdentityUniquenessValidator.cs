using System.Threading.Tasks;
using UserManagement.Application.Abstractions;
using UserManagement.Application.Common;
using UserManagement.Application.DTOs;

namespace UserManagement.Application.Validators
{
    public class IdentityUniquenessValidator : IValidator<RegisterUserRequestDto>
    {
        private readonly IUserRepository _userRepository;

        public IdentityUniquenessValidator(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<Result> ValidateAsync(RegisterUserRequestDto request)
        {
            string normalizedEmail = request.Email.Trim().ToLower();
            if (await _userRepository.ExistsByEmailAsync(normalizedEmail))
            {
                return Result.Failure("IDENTITY_ALREADY_EXISTS", "The email address is already registered or associated with a deleted account.");
            }

            if (!string.IsNullOrWhiteSpace(request.PhoneNumber))
            {
                // Note: Normalization logic should ideally be centralized or handled before this validator if reused
                // For now, mirroring the logic in UserService or assuming normalized input
                string normalizedPhone = NormalizePhoneNumber(request.PhoneNumber);
                if (await _userRepository.ExistsByPhoneAsync(normalizedPhone))
                {
                    return Result.Failure("IDENTITY_ALREADY_EXISTS", "The phone number is already registered or associated with a deleted account.");
                }
            }

            return Result.Success();
        }

        private string NormalizePhoneNumber(string phone)
        {
            var digits = new string(System.Linq.Enumerable.ToArray(System.Linq.Enumerable.Where(phone, char.IsDigit)));
            if (digits.StartsWith("880")) return "+" + digits;
            if (digits.StartsWith("0")) return "+88" + digits;
            return "+" + digits;
        }
    }
}
