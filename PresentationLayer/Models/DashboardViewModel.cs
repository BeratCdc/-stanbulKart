using EntitiyLayer.DTOs;
using EntitiyLayer.Enums;

namespace PresentationLayer.Models
{
    public class DashboardViewModel
    {
        public DashboardStatsDto Stats { get; set; }
        public List<TransactionHistoryDto> LastTransactions { get; set; }
        public TransactionType TransactionType { get; set; }
    }
}
