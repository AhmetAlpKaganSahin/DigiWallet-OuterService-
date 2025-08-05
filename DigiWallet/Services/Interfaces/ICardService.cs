using DigiCard.DigitalWalletService.DTOs.Card;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DigiCard.DigitalWalletService.Services.Interfaces
{
    public interface ICardService
    {
        Task<CardResponse> CreateCardAsync(CreateCardRequest request, string userId);
        Task<CardResponse> GetCardByIdAsync(Guid cardId);
        Task<IEnumerable<CardResponse>> GetCardsByUserIdAsync(string userId);
        Task<CardResponse> ActivateCardAsync(Guid cardId, string userId);
        Task<CardResponse> BlockCardAsync(Guid cardId, string userId);
        Task<bool> DeleteCardAsync(Guid cardId, string userId);
    }
}
