using BusinessLayer.Abstract;
using DataAccessLayer.Abstract;
using EntitiyLayer.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Concrete
{
    public class StatisticManager : IStatisticService
    {
        private readonly IStatisticDal _statisticDal;

        public StatisticManager(IStatisticDal statisticDal)
        {
            _statisticDal = statisticDal;
        }

        public List<TransactionHistoryDto> TGetLast5Transactions()
        {
            return _statisticDal.GetLast5Transactions();
        }

        public DashboardStatsDto TGetDashboardStatistics()
        {
            return _statisticDal.GetDashboardStatistics();
        }
    }
}
