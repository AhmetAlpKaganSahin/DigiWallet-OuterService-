namespace DigiCard.DigitalWalletService.DTOs.Card
{
    public class CardResponse
    {
        public Guid Id { get; set; }
        public string CardNumber { get; set; }
        public string CardHolderName { get; set; }
        public string ExpirationDate { get; set; }
        public string Status { get; set; }
        public string Nickname { get; set; }
        public decimal DailyLimit { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}