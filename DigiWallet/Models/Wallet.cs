using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DigiWallet.Models
{
    public class Wallet
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public Guid UserId { get; set; } // Links to AppUser in AuthService

        [Required]
        public decimal Balance { get; set; } = 0;

        public string Currency { get; set; } = "TRY";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime LastUpdatedAt { get; set; } = DateTime.UtcNow;

        public bool IsActive { get; set; } = true;


        public string WalletNumber { get; set; }

        public string Status { get; set; } = "Active";

        public bool IsVerified { get; set; } = false;

        // Navigation
        public ICollection<VirtualCard> VirtualCards { get; set; }
    }
}
