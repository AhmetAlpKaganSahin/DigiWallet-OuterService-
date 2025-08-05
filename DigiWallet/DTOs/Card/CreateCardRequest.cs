using System.ComponentModel.DataAnnotations;

namespace DigiCard.DigitalWalletService.DTOs.Card
{
    public class CreateCardRequest
    {
        [Required]
        public Guid WalletId { get; set; }

        [Required]
        [MaxLength(50)]
        public string CardHolderName { get; set; }

        [MaxLength(100)]
        public string Nickname { get; set; }  // "Shopping Card", "Travel Card"

        [Range(100, 10000)]
        public decimal CardLimit { get; set; } = 1000;
    }
}