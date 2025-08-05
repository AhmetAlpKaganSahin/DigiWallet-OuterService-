using DigiCard.DigitalWalletService.DTOs.Card;
using DigiCard.DigitalWalletService.Services.Interfaces;
using DigiWallet.Models;
using DigiWallet.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DigiCard.DigitalWalletService.Services.Implementations
{
    public class CardService : ICardService
    {
        private readonly WalletDbContext _context;
        private readonly ILogger<CardService> _logger;

        public CardService(WalletDbContext context, ILogger<CardService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<CardResponse> CreateCardAsync(CreateCardRequest request, string userId)
        {
            var wallet = await _context.Wallets
                .Include(w => w.VirtualCards)
                .FirstOrDefaultAsync(w => w.Id == request.WalletId && w.IsActive);

            if (wallet == null)
            {
                _logger.LogWarning("CreateCardAsync failed: Wallet not found or inactive.");
                throw new Exception("Wallet not found or inactive.");
            }

            if (wallet.UserId.ToString() != userId)
            {
                _logger.LogWarning("CreateCardAsync failed: User does not own the wallet.");
                throw new UnauthorizedAccessException("You do not own this wallet.");
            }

            var card = new VirtualCard
            {
                WalletId = wallet.Id,
                CardHolderName = request.CardHolderName,
                CardNumber = GenerateCardNumber(),
                ExpiryDate = DateTime.UtcNow.AddYears(3),
                CVV = GenerateCVV(),
                CardLimit = request.CardLimit,
                CurrentSpending = 0
            };

            await _context.VirtualCard.AddAsync(card);
            await _context.SaveChangesAsync();

            return MapToCardResponse(card);
        }

        private string MaskCardNumber(string cardNumber)
        {
            if (string.IsNullOrEmpty(cardNumber) || cardNumber.Length < 4)
                return cardNumber;

            return "****-****-****-" + cardNumber.Substring(cardNumber.Length - 4);
        }

        private string GetCardStatus(VirtualCard card)
        {
            if (card.IsBlocked)
                return "Blocked";
            if (card.IsExpired)
                return "Expired";
            return "Active";
        }

        public async Task<CardResponse> GetCardByIdAsync(Guid cardId)
        {
            var card = await _context.VirtualCard
                .Include(c => c.Wallet)
                .FirstOrDefaultAsync(c => c.Id == cardId);

            if (card == null)
                return null;

            return MapToCardResponse(card);
        }

        public async Task<IEnumerable<CardResponse>> GetCardsByUserIdAsync(string userId)
        {
            var cards = await _context.VirtualCard
                .Include(c => c.Wallet)
                .Where(c => c.Wallet.UserId.ToString() == userId)
                .ToListAsync();

            return cards.Select(MapToCardResponse);
        }

        public async Task<CardResponse> ActivateCardAsync(Guid cardId, string userId)
        {
            var card = await _context.VirtualCard
                .Include(c => c.Wallet)
                .FirstOrDefaultAsync(c => c.Id == cardId);

            if (card == null)
                return null;

            if (card.Wallet.UserId.ToString() != userId)
                throw new UnauthorizedAccessException("You do not own this card.");

            card.IsBlocked = false;
            await _context.SaveChangesAsync();

            return MapToCardResponse(card);
        }

        public async Task<CardResponse> BlockCardAsync(Guid cardId, string userId)
        {
            var card = await _context.VirtualCard
                .Include(c => c.Wallet)
                .FirstOrDefaultAsync(c => c.Id == cardId);

            if (card == null)
                return null;

            if (card.Wallet.UserId.ToString() != userId)
                throw new UnauthorizedAccessException("You do not own this card.");

            card.IsBlocked = true;
            await _context.SaveChangesAsync();

            return MapToCardResponse(card);
        }

        public async Task<bool> DeleteCardAsync(Guid cardId, string userId)
        {
            var card = await _context.VirtualCard
                .Include(c => c.Wallet)
                .FirstOrDefaultAsync(c => c.Id == cardId);

            if (card == null)
                return false;

            if (card.Wallet.UserId.ToString() != userId)
                return false;

            _context.VirtualCard.Remove(card);
            await _context.SaveChangesAsync();
            return true;
        }

        // Utility methods
        private string GenerateCardNumber()
        {
            var rnd = new Random();
            return $"{rnd.Next(4000, 4999)}-{rnd.Next(1000, 9999)}-{rnd.Next(1000, 9999)}-{rnd.Next(1000, 9999)}";
        }

        private string GenerateCVV()
        {
            var rnd = new Random();
            return rnd.Next(100, 999).ToString();
        }

        private CardResponse MapToCardResponse(VirtualCard card)
        {
            return new CardResponse
            {
                Id = card.Id,
                CardNumber = MaskCardNumber(card.CardNumber),
                CardHolderName = card.CardHolderName,
                ExpirationDate = card.ExpiryDate.ToString("MM/yy"),
                Status = GetCardStatus(card),
                Nickname = card.CardHolderName,
                DailyLimit = card.CardLimit,
                CreatedAt = card.CreatedAt,
            };
        }
    }
}
