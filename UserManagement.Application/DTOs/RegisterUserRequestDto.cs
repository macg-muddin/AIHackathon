using System.ComponentModel.DataAnnotations;
using UserManagement.Application.Abstractions;

namespace UserManagement.Application.DTOs
{
    public class RegisterUserRequestDto : IUserValidationProfile
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Phone]
        public string? PhoneNumber { get; set; }

        public string? DisplayName { get; set; }

        [Required]
        public string Password { get; set; } = string.Empty;

        [Required]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        public string LastName { get; set; } = string.Empty;

        public DateTime? DateOfBirth { get; set; }
    }

    public class UpdateUserRequestDto : IUserValidationProfile
    {
        [Required]
        public Guid Id { get; set; }

        [Phone]
        public string? PhoneNumber { get; set; }

        public string? DisplayName { get; set; }

        [Required]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        public string LastName { get; set; } = string.Empty;

        public DateTime? DateOfBirth { get; set; }
    }

    public class AdminCreateUserRequestDto : IUserValidationProfile
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MinLength(3)]
        public string Username { get; set; } = string.Empty;

        public string? Password { get; set; } // Can be auto-generated if null

        [Required]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        public string LastName { get; set; } = string.Empty;

        public string? PhoneNumber { get; set; }
        public string? DisplayName { get; set; }
        public DateTime? DateOfBirth { get; set; }

        public List<string> Roles { get; set; } = new List<string>();
    }

    public class UserResponseDto
    {
        public Guid Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string? DisplayName { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateTime? DateOfBirth { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
