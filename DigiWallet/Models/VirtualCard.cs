using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DigiWallet.Models
{
    public class VirtualCard
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [StringLength(16, MinimumLength = 16)]
        public string CardNumber { get; set; }

        [Required]
        [StringLength(100)]
        public string CardHolderName { get; set; }

        [Required]
        public DateTime ExpiryDate { get; set; }

        [Required]
        [StringLength(3, MinimumLength = 3)]
        public string CVV { get; set; }

        public decimal CardLimit { get; set; }

        public decimal CurrentSpending { get; set; } = 0;

        public bool IsBlocked { get; set; } = false;

        [NotMapped]
        public bool IsExpired => DateTime.UtcNow > ExpiryDate;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Required]
        [ForeignKey("Wallet")]
        public Guid WalletId { get; set; }

        public Wallet Wallet { get; set; }
    }
}
