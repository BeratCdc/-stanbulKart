using EntitiyLayer.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Abstract
{
    public interface IStatisticService
    {
        public DashboardStatsDto TGetDashboardStatistics();
        public List<TransactionHistoryDto> TGetLast5Transactions();
    }
}
