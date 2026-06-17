using Dapper;
using DataAccessLayer.Abstract;
using EntitiyLayer.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Concrete
{
    public class DapperStatisticRepository : DapperGenericRepository<DashboardStatsDto>, IStatisticDal
    {
        public DapperStatisticRepository(DbConnectionFactory connectionFactory) : base(connectionFactory)
        {

        }
        public DashboardStatsDto GetDashboardStatistics()
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                string sql = @"
                SELECT 
                (SELECT COUNT(*) FROM Users) AS TotalUsers,
                (SELECT COUNT(*) FROM Cards) AS TotalCards,
                -- Sadece aktif kartların bakiyesini topluyoruz, NULL gelirse 0 yapıyoruz (COALESCE)
                (SELECT COALESCE(SUM(Balance), 0) FROM Cards WHERE IsActive = 1) AS TotalSystemVolume,
                (SELECT COUNT(*) FROM CardTransactions) AS TotalTransactions;";
                return connection.QuerySingle<DashboardStatsDto>(sql);
            }
        }
        public List<TransactionHistoryDto> GetLast5Transactions()
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                // Önceki sorgumuzun aynısı, tek farkı en sondaki LIMIT 5 ve ORDER BY
                string sql = @"
            SELECT 
                ct.Id AS TransactionId,
                u.FirstName || ' ' || u.LastName AS FullName, 
                c.CardNumber,
                ct.Amount,
                ct.TransactionType,
                strftime('%d.%m.%Y %H:%M', ct.TransactionDate) AS TransactionDate,
                ct.Description
            FROM CardTransactions ct
            INNER JOIN Cards c ON ct.CardId = c.Id
            INNER JOIN Users u ON c.UserId = u.Id
            ORDER BY ct.TransactionDate DESC
            LIMIT 5";

                return connection.Query<TransactionHistoryDto>(sql).ToList();
            }
        }
    }
}
