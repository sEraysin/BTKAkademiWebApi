using System.ComponentModel.DataAnnotations;

namespace Entities.DataTransferObjects
{
    public record UserForRegistrationDto
    {
        public string? FirstName { get; init; }

        public string? LastName { get; init; }

        [Required(ErrorMessage = "Username is required")]
        public string UserName { get; init; } = null!;

        [Required(ErrorMessage = "Password is required")]
        public string Password { get; init; } = null!;

        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string? Email { get; init; }

        [Phone(ErrorMessage = "Invalid phone number")]
        public string? PhoneNumber { get; init; }

        public ICollection<string> Roles { get; init; } = new List<string>();
    }
}