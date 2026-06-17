using Dapper;
using DataAccessLayer.Abstract;
using EntitiyLayer.Entities;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Concrete
{
    public class DapperSubscriptionPackageRepository : DapperGenericRepository<SubscriptionPackage>, ISubscriptionPackageDal
    {
        public DapperSubscriptionPackageRepository(DbConnectionFactory connectionFactory) : base(connectionFactory)
        {
        }
        public List<SubscriptionPackage> GetActivePackages()
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                // Sadece IsActive = 1 olanları getirir
                string sql = "SELECT * FROM SubscriptionPackages WHERE IsActive = 1";
                return connection.Query<SubscriptionPackage>(sql).ToList();
            }
        }
    }
}
