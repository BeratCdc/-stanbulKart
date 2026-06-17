using Dapper;
using DataAccessLayer.Abstract;
using DataAccessLayer.Concrete;
using EntitiyLayer.DTOs;
using EntitiyLayer.Entities;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Concrete
{
    public class DapperCardSubscriptionRepository : DapperGenericRepository<CardSubscription>, ICardSubscriptionDal
    {
        public DapperCardSubscriptionRepository(DbConnectionFactory connectionFactory) : base(connectionFactory)
        {
        }

        public CardSubscription GetActiveSubscription(int cardId)
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                string sql = @"
            SELECT cs.*, sp.* FROM CardSubscriptions cs
            INNER JOIN SubscriptionPackages sp ON cs.SubscriptionPackageId = sp.Id
            WHERE cs.CardId = @CardId 
              AND cs.IsActive = 1 
              AND cs.RemainingPasses > 0 
              AND cs.EndDate >= @Now";

                // Dapper'ın Sihri: "İki tabloyu al, cs'nin içindeki sp kutusuna yerleştir ve bana cs'yi geri ver"
                var result = connection.Query<CardSubscription, SubscriptionPackage, CardSubscription>(
                    sql,
                    (cs, sp) =>
                    {
                        cs.SubscriptionPackage = sp; // O [Write(false)] dediğimiz kutuyu burada dolduruyoruz!
                        return cs;
                    },
                    new { CardId = cardId, Now = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") } // SQLite tarih formatı
                ).FirstOrDefault();

                return result;
            }
        }
        public List<SubscriptionDetailDto> GetSubscriptionsByUserId(int userId)
        {
            // Kendi sistemindeki SQLite bağlantı nesneni kullan (using bloğu)
            using (var connection = _connectionFactory.CreateConnection())
            {
                // 3 Tabloyu (Abonmanlar, Kartlar, Paketler) birbirine diken o harika SQL:
                string sql = @"
            SELECT 
                cs.Id,
                c.CardNumber,
                sp.PackageName,
                cs.RemainingPasses,
                sp.TotalPassLimit as TotalPasses,
                cs.StartDate,
                cs.EndDate,
                cs.IsActive
            FROM CardSubscriptions cs
            INNER JOIN Cards c ON cs.CardId = c.Id
            INNER JOIN SubscriptionPackages sp ON cs.SubscriptionPackageId = sp.Id
            WHERE c.UserId = @UserId
            ORDER BY cs.EndDate DESC";
                // En son alınan abonman en üstte çıksın diye DESC yaptık

                // Dapper sihrini konuşturuyor ve SQL sonucunu DTO listesine çeviriyor:
                var result = connection.Query<SubscriptionDetailDto>(sql, new { UserId = userId }).ToList();

                return result;
            }
        }

        public (List<SubscriptionDetailDto> Data, int TotalCount, int FilteredCount) GetUserSubscriptionsServerSide(int userId, string searchValue, int skip, int take)
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                // 1. TOPLAM SAYI SORGUSU (Sadece bu kullanıcının kartlarına bağlı abonmanlar)
                string countSql = @"SELECT COUNT(*) FROM CardSubscriptions cs 
                           JOIN Cards c ON cs.CardId = c.Id 
                           WHERE c.UserId = @UserId";
                int totalCount = connection.ExecuteScalar<int>(countSql, new { UserId = userId });

                // 2. ARAMA ŞARTI (JOIN'li tabloya göre güncellendi)
                string searchCondition = " WHERE c.UserId = @UserId";
                if (!string.IsNullOrEmpty(searchValue))
                {
                    // Kullanıcı paket adına veya kart numarasına göre arama yapabilsin
                    searchCondition += " AND (sp.PackageName LIKE @Search OR c.CardNumber LIKE @Search)";
                }

                // 3. FİLTRELENMİŞ SAYI SORGUSU
                string countFilteredSql = $@"SELECT COUNT(*) FROM CardSubscriptions cs
                                    JOIN Cards c ON cs.CardId = c.Id
                                    JOIN SubscriptionPackages sp ON cs.SubscriptionPackageId = sp.Id
                                    {searchCondition}";
                int filteredCount = connection.ExecuteScalar<int>(countFilteredSql, new { UserId = userId, Search = $"%{searchValue}%" });

                // 4. ASIL VERİ SORGUSU (JOIN İLE İSİMLERİ GETİRME)
                string dataSql = $@"SELECT 
                                cs.*, 
                                c.CardNumber, 
                                sp.PackageName, 
                                sp.TotalPassLimit as TotalPasses 
                           FROM CardSubscriptions cs
                           JOIN Cards c ON cs.CardId = c.Id
                           JOIN SubscriptionPackages sp ON cs.SubscriptionPackageId = sp.Id
                           {searchCondition}
                           ORDER BY cs.Id DESC
                           LIMIT @Take OFFSET @Skip";

                var data = connection.Query<SubscriptionDetailDto>(dataSql, new
                {
                    UserId = userId,
                    Search = $"%{searchValue}%",
                    Take = take,
                    Skip = skip
                }).ToList();

                return (data, totalCount, filteredCount);
            }
        }
    }
}
