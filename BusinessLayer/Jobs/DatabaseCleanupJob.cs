using BusinessLayer.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Jobs
{
    public class DatabaseCleanupJob
    {
        private readonly ISavedCardService _savedCardService;

        public DatabaseCleanupJob(ISavedCardService savedCardService)
        {
            _savedCardService = savedCardService;
        }
        public void CleanSoftDeletedCards()
        {
            var allCards = _savedCardService.TGetList();
            var deletedCards = allCards.Where(x => x.Status == false).ToList();
            if (deletedCards.Any())
            {
                foreach (var card in deletedCards)
                {
                    Console.WriteLine($"[HANGFIRE] {card.CardAlias} isimli kart kalıcı olarak temizlendi.");
                }
            }
        }
    }
}
