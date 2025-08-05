using System.ComponentModel.DataAnnotations;
using DigiCard.Constants;

namespace DigiCard.Models
{
    public class User
    {
        [Key]
        public Guid GUID { get; set; }  = Guid.NewGuid();
        [Required]
        [StringLength(11, MinimumLength = 11, ErrorMessage = "National ID must be exactly 11 characters.")]
        public string NationalId { get; set; }
        [Required]
        public string UserName { get; set; }
        [Required,EmailAddress]
        public string Email { get; set; }
        [Required]
        public string Password { get; set; }
        [Phone]
        public string PhoneNumber { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; }
        [Required]
        public string Role { get; set; } = UserRoles.User; // Default role
    }

}
