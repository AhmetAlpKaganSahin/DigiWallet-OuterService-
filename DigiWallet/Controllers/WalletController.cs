using DigiCard.DigitalWalletService.DTOs.Card;
using DigiWallet.Models;
using DigiCard.DigitalWalletService.Services.Implementations;
using DigiCard.DigitalWalletService.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DigiWallet.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class VirtualCardsController : ControllerBase
    {
        private readonly ICardService _cardService;

        public VirtualCardsController(ICardService cardService)
        {
            _cardService = cardService;
        }

        // POST: api/VirtualCards
        [HttpPost]
        public async Task<IActionResult> CreateCard([FromBody] CreateCardRequest request)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized("User ID not found in token");

            var card = await _cardService.CreateCardAsync(request, userId);
            if (card == null) return BadRequest("Card creation failed");

            return Ok(card);
        }

        // GET: api/VirtualCards
        [HttpGet]
        public async Task<IActionResult> GetCards()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var cards = await _cardService.GetCardsByUserIdAsync(userId);
            return Ok(cards);
        }

        // DELETE: api/VirtualCards/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCard(Guid id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await _cardService.DeleteCardAsync(id, userId);

            if (!result) return NotFound("Card not found or access denied");

            return NoContent();
        }
    }
}
