using Dapper;
using DataAccessLayer.Abstract;
using EntitiyLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Concrete
{
    public class DapperCampaignRepository : DapperGenericRepository<Campaign>, ICampaignDal
    {
        public DapperCampaignRepository(DbConnectionFactory connectionFactory) : base(connectionFactory)
        {
        }

        public Campaign GetActiveCampaign()
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                // Sadece durumu 'Aktif' olan ilk kampanyayı getir
                string sql = "SELECT * FROM Campaigns WHERE IsActive = 1 AND IsDeleted = 0 LIMIT 1";
                return connection.QueryFirstOrDefault<Campaign>(sql);
            }
        }
        public (List<Campaign> Data, int TotalCount, int FilteredCount) GetCampaignsServerSide(string searchValue, int skip, int take)
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                // Sadece silinmemiş olanları say (IsDeleted = 0)
                int totalCount = connection.ExecuteScalar<int>("SELECT COUNT(*) FROM Campaigns WHERE IsDeleted = 0");

                // Arama şartını silinmemiş olanlar içinde yap
                string searchCondition = " WHERE IsDeleted = 0";
                if (!string.IsNullOrEmpty(searchValue))
                {
                    searchCondition += " AND Name LIKE @Search";
                }

                string countFilteredSql = $"SELECT COUNT(*) FROM Campaigns {searchCondition}";
                int filteredCount = connection.ExecuteScalar<int>(countFilteredSql, new { Search = $"%{searchValue}%" });

                string dataSql = $@"SELECT * FROM Campaigns {searchCondition} 
                                   ORDER BY Id DESC 
                                   LIMIT @Take OFFSET @Skip";

                var data = connection.Query<Campaign>(dataSql, new { Search = $"%{searchValue}%", Take = take, Skip = skip }).ToList();

                return (data, totalCount, filteredCount);
            }
        }
        public int GetActiveCampaignCount()
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                return connection.ExecuteScalar<int>("SELECT COUNT(*) FROM Campaigns WHERE IsDeleted = 0");
            }
        }
        public void DeactivateOtherCampaigns(int? excludeId = null)
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                string sql = "UPDATE Campaigns SET IsActive = 0 WHERE IsDeleted = 0";
                if (excludeId.HasValue)
                {
                    sql += " AND Id != @ExcludeId";
                    connection.Execute(sql, new { ExcludeId = excludeId.Value });
                }
                else
                {
                    connection.Execute(sql);
                }
            }
        }
        public void SoftDelete(int id)
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                connection.Execute("UPDATE Campaigns SET IsDeleted = 1, IsActive = 0 WHERE Id = @Id", new { Id = id });
            }
        }
        public void Insert(Campaign campaign)
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                string sql = @"INSERT INTO Campaigns 
                       (Name, MinDepositAmount, MaxRewardLimit, RewardPercentage, IsActive, IsDeleted) 
                       VALUES 
                       (@Name, @MinDepositAmount, @MaxRewardLimit, @RewardPercentage, @IsActive, 0)";

                connection.Execute(sql, campaign);
            }
        }

        // 2. GÜNCELLEME (UPDATE)
        public void Update(Campaign campaign)
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                string sql = @"UPDATE Campaigns SET 
                       Name = @Name, 
                       MinDepositAmount = @MinDepositAmount, 
                       MaxRewardLimit = @MaxRewardLimit, 
                       RewardPercentage = @RewardPercentage, 
                       IsActive = @IsActive 
                       WHERE Id = @Id";

                connection.Execute(sql, campaign);
            }
        }

        // 3. ID'YE GÖRE GETİRME (GET BY ID - Modalı doldurmak için)
        public Campaign GetById(int id)
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                // Sadece silinmemiş olanı getiriyoruz
                string sql = "SELECT * FROM Campaigns WHERE Id = @Id AND IsDeleted = 0";
                return connection.QueryFirstOrDefault<Campaign>(sql, new { Id = id });
            }
        }

       
    }
}
