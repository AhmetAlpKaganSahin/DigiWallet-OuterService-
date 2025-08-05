using System.ComponentModel.DataAnnotations;

namespace DigiCard.DTOs.Auth
{
    public class LoginRequest
    {
        [Required]
        public string Identifier { get; set; }

        [Required]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters long.")]
        public string Password { get; set; }

    }
}
