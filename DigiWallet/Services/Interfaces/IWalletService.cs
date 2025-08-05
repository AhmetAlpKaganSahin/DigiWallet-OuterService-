using DigiCard.DigitalWalletService.DTOs.Wallet;

namespace DigiCard.DigitalWalletService.Services.Interfaces
{
    public interface IWalletService
    {
        Task<WalletResponse> CreateWalletAsync(CreateWalletRequest request);
        Task<WalletResponse> GetWalletByIdAsync(Guid walletId);
        Task<IEnumerable<WalletResponse>> GetUserWalletsAsync(Guid userId);
        Task<WalletResponse> UpdateWalletStatusAsync(Guid walletId, string status);
        Task<bool> DeleteWalletAsync(Guid walletId);
    }
}