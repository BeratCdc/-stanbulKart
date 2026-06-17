using BusinessLayer.Abstract;
using EntitiyLayer.Entities;
using EntitiyLayer.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using WebApi.DTOS;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TurnikeController : ControllerBase
    {
        private readonly ICardService _cardService;
        private readonly ICardSubscriptionService _cardSubscriptionService;
        private readonly ICardTransactionService _cardTransactionService;
        public TurnikeController(ICardService cardService, ICardSubscriptionService cardSubscriptionService, ICardTransactionService cardTransactionService)
        {
            _cardService = cardService;
            _cardSubscriptionService = cardSubscriptionService;
            _cardTransactionService = cardTransactionService;
        }
        [HttpPost("gecis")]
        public IActionResult PassTurnstile([FromBody] TurnikePassRequest request)
        {
            var card = _cardService.TGetCardByCardNumber(request.CardNumber);
            if (card == null)
            {
                return NotFound(new { message = "Kart bulunamadı." });
            }
            decimal gecisUcreti = 15.00m;
            var activeSubscription = _cardSubscriptionService.TGetActiveSubscriptionByCardId(card.Id);
            if (activeSubscription != null && activeSubscription.EndDate >= DateTime.Now && activeSubscription.RemainingPasses > 0)
            {
                activeSubscription.RemainingPasses -= 1; 

                if (activeSubscription.RemainingPasses == 0)
                {
                    activeSubscription.IsActive = false;
                }

                _cardSubscriptionService.TUpdate(activeSubscription);
                _cardTransactionService.TInsert(new CardTransaction
                {
                    CardId = card.Id,
                    Amount = 0, // Abonman olduğu için paradan düşmedi
                    TransactionType = TransactionType.Abonman,
                    TransactionDate = DateTime.Now,
                    Description= $"Abonman Basıldı Kalan Hak: {activeSubscription.RemainingPasses}"
                });
                return Ok(new
                {
                    message = $"Abonman kullanıldı. Kalan Biniş Hakkı: {activeSubscription.RemainingPasses} |",
                    KalanBakiye = card.Balance
                });
            }
            else
            {
                if (card.Balance < gecisUcreti)
                {
                    return BadRequest(new { message = "Yetersiz bakiye. Lütfen yükleme yapın veya abonman alın." });
                }

                _cardService.TDeductBalanceFromCard(card.Id, gecisUcreti);
                decimal guncelBakiye = card.Balance - gecisUcreti;
                _cardTransactionService.TInsert(new CardTransaction
                {
                    CardId = card.Id,
                    Amount = gecisUcreti, // 15 TL
                    TransactionType = TransactionType.Deposit,
                    TransactionDate = DateTime.Now,
                    Description = "Tam geçiş başarılı. 15 TL çekildi."
                });
                return Ok(new
                {
                    message = "Tam geçiş başarılı. 15 TL çekildi.",
                    KalanBakiye = guncelBakiye
                });
            }           
        }
    }
}
