using System.Threading.Tasks;
using UserManagement.Application.Abstractions;
using UserManagement.Application.Common;
using UserManagement.Application.DTOs;

namespace UserManagement.Application.Validators
{
    public class AdminIdentityUniquenessValidator : IValidator<AdminCreateUserRequestDto>
    {
        private readonly IUserRepository _userRepository;

        public AdminIdentityUniquenessValidator(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<Result> ValidateAsync(AdminCreateUserRequestDto request)
        {
            if (await _userRepository.ExistsByEmailAsync(request.Email.Trim().ToLower()))
            {
                return Result.Failure("IDENTITY_ALREADY_EXISTS", "The email address is already registered.");
            }

            if (await _userRepository.ExistsByUsernameAsync(request.Username.Trim().ToLower()))
            {
                return Result.Failure("IDENTITY_ALREADY_EXISTS", "The username is already taken.");
            }

            if (!string.IsNullOrWhiteSpace(request.PhoneNumber))
            {
                var digits = new string(System.Linq.Enumerable.ToArray(System.Linq.Enumerable.Where(request.PhoneNumber, char.IsDigit)));
                string normalizedPhone;
                if (digits.StartsWith("880")) normalizedPhone = "+" + digits;
                else if (digits.StartsWith("0")) normalizedPhone = "+88" + digits;
                else normalizedPhone = "+" + digits;

                if (await _userRepository.ExistsByPhoneAsync(normalizedPhone))
                {
                    return Result.Failure("IDENTITY_ALREADY_EXISTS", "The phone number is already registered.");
                }
            }

            return Result.Success();
        }
    }
}
