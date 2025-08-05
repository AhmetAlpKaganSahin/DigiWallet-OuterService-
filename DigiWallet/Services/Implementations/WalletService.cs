using DigiWallet.Persistence;
using DigiCard.DigitalWalletService.DTOs.Wallet;
using DigiWallet.Models;
using DigiCard.DigitalWalletService.Services.Interfaces;
using DigiWallet.Models;
using DigiWallet.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DigiCard.DigitalWalletService.Services.Implementations
{
    public class WalletService : IWalletService
    {
        private readonly WalletDbContext _context;

        public WalletService(WalletDbContext context)
        {
            _context = context;
        }

        public async Task<WalletResponse> CreateWalletAsync(CreateWalletRequest request)
        {
            // Generate unique wallet number
            var walletNumber = await GenerateWalletNumberAsync();

            var wallet = new Wallet
            {
                Id = Guid.NewGuid(),
                UserId = request.UserId,
                WalletNumber = walletNumber,
                Currency = request.Currency,
                Balance = 0,
                Status = "Active",
                IsVerified = false,
                CreatedAt = DateTime.UtcNow
            };

            _context.Wallets.Add(wallet);
            await _context.SaveChangesAsync();

            return new WalletResponse
            {
                Id = wallet.Id,
                WalletNumber = wallet.WalletNumber,
                Balance = wallet.Balance,
                Currency = wallet.Currency,
                Status = wallet.Status,
                IsVerified = wallet.IsVerified,
                CreatedAt = wallet.CreatedAt,
                CardCount = 0
            };
        }

        public async Task<WalletResponse> GetWalletByIdAsync(Guid walletId)
        {
            var wallet = await _context.Wallets
                .Include(w => w.VirtualCards)
                .FirstOrDefaultAsync(w => w.Id == walletId);

            if (wallet == null)
                throw new Exception("Wallet not found");

            return new WalletResponse
            {
                Id = wallet.Id,
                WalletNumber = wallet.WalletNumber,
                Balance = wallet.Balance,
                Currency = wallet.Currency,
                Status = wallet.Status,
                IsVerified = wallet.IsVerified,
                CreatedAt = wallet.CreatedAt,
                CardCount = wallet.VirtualCards?.Count ?? 0
            };
        }

        public async Task<IEnumerable<WalletResponse>> GetUserWalletsAsync(Guid userId)
        {
            var wallets = await _context.Wallets
                .Include(w => w.VirtualCards)
                .Where(w => w.UserId == userId)
                .ToListAsync();

            return wallets.Select(w => new WalletResponse
            {
                Id = w.Id,
                WalletNumber = w.WalletNumber,
                Balance = w.Balance,
                Currency = w.Currency,
                Status = w.Status,
                IsVerified = w.IsVerified,
                CreatedAt = w.CreatedAt,
                CardCount = w.VirtualCards?.Count ?? 0
            });
        }

        public async Task<WalletResponse> UpdateWalletStatusAsync(Guid walletId, string status)
        {
            var wallet = await _context.Wallets.FindAsync(walletId);
            if (wallet == null)
                throw new Exception("Wallet not found");

            wallet.Status = status;
            await _context.SaveChangesAsync();

            return await GetWalletByIdAsync(walletId);
        }

        public async Task<bool> DeleteWalletAsync(Guid walletId)
        {
            var wallet = await _context.Wallets.FindAsync(walletId);
            if (wallet == null)
                return false;

            _context.Wallets.Remove(wallet);
            await _context.SaveChangesAsync();
            return true;
        }

        private async Task<string> GenerateWalletNumberAsync()
        {
            string walletNumber;
            do
            {
                // Generate format: DW-1234567890
                var random = new Random();
                var number = random.Next(1000000000, int.MaxValue);
                walletNumber = $"DW-{number}";
            }
            while (await _context.Wallets.AnyAsync(w => w.WalletNumber == walletNumber));

            return walletNumber;
        }
    }
}