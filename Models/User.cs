using System;

namespace UserManagementAPI.Models
{
    public class User
    {
        public Guid Id { get; set; }
        public string FirstName { get; set; } = default!;
        public string LastName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public DateTime CreatedAt { get; set; }
    }

    public class UserCreateDto
    {
        [System.ComponentModel.DataAnnotations.Required]
        [System.ComponentModel.DataAnnotations.MinLength(1)]
        public string FirstName { get; set; } = default!;

        [System.ComponentModel.DataAnnotations.Required]
        [System.ComponentModel.DataAnnotations.MinLength(1)]
        public string LastName { get; set; } = default!;

        [System.ComponentModel.DataAnnotations.Required]
        [System.ComponentModel.DataAnnotations.EmailAddress]
        public string Email { get; set; } = default!;
    }

    public class UserUpdateDto
    {
        [System.ComponentModel.DataAnnotations.MinLength(1)]
        public string? FirstName { get; set; }

        [System.ComponentModel.DataAnnotations.MinLength(1)]
        public string? LastName { get; set; }

        [System.ComponentModel.DataAnnotations.EmailAddress]
        public string? Email { get; set; }
    }
}
