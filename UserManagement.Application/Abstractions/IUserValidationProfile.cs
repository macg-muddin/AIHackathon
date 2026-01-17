using System;

namespace UserManagement.Application.Abstractions
{
    public interface IUserValidationProfile
    {
        string? PhoneNumber { get; }
        string? DisplayName { get; }
        string FirstName { get; }
        string LastName { get; }
        DateTime? DateOfBirth { get; }
    }
}
