using Dapper;
using DataAccessLayer.Abstract;
using EntitiyLayer.DTOs;
using EntitiyLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace DataAccessLayer.Concrete
{
    public class DapperCardTransactionRepository : DapperGenericRepository<CardTransaction>, ICardTransactionDal
    {
        public DapperCardTransactionRepository(DbConnectionFactory connectionFactory) : base(connectionFactory)
        {
        }
        public (List<TransactionHistoryDto> Data, int TotalCount, int FilteredCount) GetTransactionsServerSide(int userId, string searchValue, int skip, int take)
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                // 1. Toplam Kayıt Sayısı
                int totalCount = connection.ExecuteScalar<int>(
                    "SELECT COUNT(*) FROM CardTransactions ct INNER JOIN Cards c ON ct.CardId = c.Id WHERE c.UserId = @UserId",
                    new { UserId = userId });

                // 2. Arama Şartı (Search)
                string searchCondition = "";
                if (!string.IsNullOrEmpty(searchValue))
                {
                    // Güvenlik için parametreli arama yapıyoruz
                    searchCondition = " AND (ct.Description LIKE @Search OR c.CardNumber LIKE @Search)";
                }

                // 3. Filtrelenmiş Kayıt Sayısı
                string countFilteredSql = $"SELECT COUNT(*) FROM CardTransactions ct INNER JOIN Cards c ON ct.CardId = c.Id WHERE c.UserId = @UserId {searchCondition}";
                int filteredCount = connection.ExecuteScalar<int>(countFilteredSql, new { UserId = userId, Search = $"%{searchValue}%" });

                // 4. LIMIT ve OFFSET ile sadece o sayfanın verilerini çek
                string dataSql = $@"
                SELECT 
                    ct.Id AS TransactionId,
                    c.CardNumber,
                    ct.Amount,
                    ct.TransactionType,
                    strftime('%d.%m.%Y %H:%M', ct.TransactionDate) AS TransactionDate,
                    ct.Description
                FROM CardTransactions ct
                INNER JOIN Cards c ON ct.CardId = c.Id
                WHERE c.UserId = @UserId {searchCondition}
                ORDER BY ct.TransactionDate DESC
                LIMIT @Take OFFSET @Skip";

                var data = connection.Query<TransactionHistoryDto>(dataSql, new { UserId = userId, Search = $"%{searchValue}%", Take = take, Skip = skip }).ToList();

                return (data, totalCount, filteredCount);
            }
        }
    }
}
