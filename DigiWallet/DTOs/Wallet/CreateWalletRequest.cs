using System.ComponentModel.DataAnnotations;

namespace DigiCard.DigitalWalletService.DTOs.Wallet
{
    public class CreateWalletRequest
    {
        [Required]
        public Guid UserId { get; set; }  // From UserService

        [Required]
        [MaxLength(3)]
        public string Currency { get; set; } = "USD";

        [MaxLength(20)]
        public string Type { get; set; } = "Personal";  // Personal, Business
    }
}