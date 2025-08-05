using System.ComponentModel.DataAnnotations;

namespace DigiCard.DTOs.Auth
{
    public class RegisterRequest
    {
        [Required]
        public string NationalId { get; set; } // TC Kimlik No or similar unique ID

        [Required]
        public string UserName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters long.")]
        public string Password { get; set; }

        [Phone]
        public string PhoneNumber { get; set; }

        // Add role property (optional, but for admin/support/compliance creation)
        public string Role { get; set; } = "User";  // default role is User
    }
}
