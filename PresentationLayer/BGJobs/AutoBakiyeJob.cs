using BusinessLayer.Abstract;

namespace PresentationLayer.BGJobs
{
    public class AutoBakiyeJob
    {
        private readonly ICardService _cardService;

        public AutoBakiyeJob(ICardService cardService)
        {
            _cardService = cardService;
        }
        public void CheckAndLoadBalances()
        {
            var cards = _cardService.TGetCardsForAutoLoad();            
            foreach (var card in cards)
            {
                _cardService.TAddBalanceToCard(card.Id, 50.00m, "Otomatik yükleme yapıldı.");
            }
        }
    }
}
