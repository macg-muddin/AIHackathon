using System;
using System.Collections.Generic;

namespace UserManagement.Domain.Entities
{
    public class User
    {
        public Guid Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string? Username { get; set; }
        public string? PhoneNumber { get; set; }
        public string? DisplayName { get; set; }
        public string PasswordHash { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateTime? DateOfBirth { get; set; }
        public List<string> Roles { get; set; } = new List<string>();
        public bool IsActive { get; set; } = true;
        public bool IsDeleted { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // Optimistic Concurrency
        public int Version { get; set; } = 1;

        public void Deactivate() => IsActive = false;
        public void Activate() => IsActive = true;
        public void Delete() => IsDeleted = true;
    }
}
