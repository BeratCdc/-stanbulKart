using Dapper;
using DataAccessLayer.Abstract;
using EntitiyLayer.Entities;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Concrete
{
    public class DapperNotificationRepository : DapperGenericRepository<Notification>, INotificationDal
    {
        public DapperNotificationRepository(DbConnectionFactory connectionFactory) : base(connectionFactory)
        {
        }
        public List<Notification> GetUnreadNotificationsByUserId(int userId)
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                string sql = "SELECT * FROM Notifications WHERE UserId = @userId AND IsRead = 0 AND IsDeleted = 0 ORDER BY CreatedDate DESC";
                return connection.Query<Notification>(sql, new { userId }).ToList();
            }
        }
        public List<Notification> GetAllNotificationsByUserId(int userId)
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                // DİKKAT: IsRead = 0 şartı yok. Geçmişteki her şeyi getiriyoruz.
                string sql = "SELECT * FROM Notifications WHERE UserId = @userId AND IsDeleted = 0 ORDER BY CreatedDate DESC";
                return connection.Query<Notification>(sql, new { userId }).ToList();
            }
        }
    }
}
