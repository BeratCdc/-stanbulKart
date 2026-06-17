using EntitiyLayer.Entities;

namespace PresentationLayer.Areas.Admin.Models
{
    public class AdminBalanceViewModel
    {
        public List<User> AllUsers { get; set; }

        public int SelectedUserId { get; set; }
        public List<Card> AllCards { get; set; }
        public int SelectedCardId { get; set; }
        public decimal Amount { get; set; }
        public string OperationType { get; set; } // "Add" veya "Deduct"
    }
}
