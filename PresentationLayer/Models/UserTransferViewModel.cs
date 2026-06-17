using EntitiyLayer.Entities;

namespace PresentationLayer.Models
{
    public class UserTransferViewModel
    {
        public List<Card> MyCards { get; set; }

        // Formdan bize post edilecek veriler
        public int SenderCardId { get; set; }
        public string ReceiverCardNumber { get; set; } // Alıcının kart numarası (Id değil!)
        public decimal Amount { get; set; }
        public int? ReceiverCardId { get; set; }
    }
}
