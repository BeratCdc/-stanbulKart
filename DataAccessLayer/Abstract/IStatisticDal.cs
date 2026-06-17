using EntitiyLayer.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Abstract
{
    public interface IStatisticDal
    {
        public DashboardStatsDto GetDashboardStatistics();
        public List<TransactionHistoryDto> GetLast5Transactions();
    }
}
