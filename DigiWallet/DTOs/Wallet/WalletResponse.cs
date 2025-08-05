namespace DigiCard.DigitalWalletService.DTOs.Wallet
{
    public class WalletResponse
    {
        public Guid Id { get; set; }
        public string WalletNumber { get; set; }
        public decimal Balance { get; set; }
        public string Currency { get; set; }
        public string Status { get; set; }
        public bool IsVerified { get; set; }
        public DateTime CreatedAt { get; set; }
        public int CardCount { get; set; }  // How many cards this wallet has
    }
}