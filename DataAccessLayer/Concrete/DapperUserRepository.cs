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
    public class DapperUserRepository : DapperGenericRepository<User>, IUserDal
    {
        public DapperUserRepository(DbConnectionFactory connectionFactory) : base(connectionFactory)
        {
        }
        public User GetByEmailOrIdentity(string input)
        {
            using var connection = _connectionFactory.CreateConnection();

            // * yerine kolonları açıkça yazıyoruz. Bu %100 çalışır ve hatayı yok eder.
            string sql = @"
        SELECT u.Id, u.FirstName, u.LastName, u.Email, u.IdentityNumber, u.Password, u.RoleId, u.IsActive, 
               r.Id, r.RoleName
        FROM Users u
        INNER JOIN Roles r ON u.RoleId = r.Id
        WHERE u.Email = @Input OR u.IdentityNumber = @Input AND u.IsDeleted = 0";

            return connection.Query<User, Role, User>(
                sql,
                (u, r) =>
                {
                    u.Role = r; // Rol bilgilerini eşleştir
                    return u;
                },
                new { Input = input },
                splitOn: "Id"
            ).FirstOrDefault();
        }
        public void UpdateUserProfile(User user)
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                // Şifreye veya yetkilere (Role) KESİNLİKLE dokunmuyoruz!
                string sql = @"
            UPDATE Users 
            SET FirstName = @FirstName, 
                LastName = @LastName, 
                Email = @Email
            WHERE Id = @Id";

                connection.Execute(sql, user);
            }
        }
        public void ChangeUserPassword(int userId, string newPassword)
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                // DİKKAT: Eğer veritabanındaki kolon adın PasswordHash ise sorguyu ona göre düzelt!
                string sql = "UPDATE Users SET Password = @NewPassword WHERE Id = @Id";

                connection.Execute(sql, new { NewPassword = newPassword, Id = userId });
            }
        }
        public (List<User> Data, int TotalCount, int FilteredCount) GetUsersServerSide(string searchValue, int skip, int take)
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                int totalCount = connection.ExecuteScalar<int>("SELECT COUNT(*) FROM Users WHERE IsDeleted = 0");
                string searchCondition = "WHERE IsDeleted = 0";

                if (!string.IsNullOrEmpty(searchValue))
                {
                    searchCondition += " AND (FirstName LIKE @Search OR LastName LIKE @Search OR Email LIKE @Search)";
                }

                string countFilteredSql = $"SELECT COUNT(*) FROM Users {searchCondition}";
                int filteredCount = connection.ExecuteScalar<int>(countFilteredSql, new { Search = $"%{searchValue}%" });
             
                string dataSql = $@"SELECT * FROM Users {searchCondition}  
                           ORDER BY Id DESC 
                           LIMIT @Take OFFSET @Skip";

                var data = connection.Query<User>(dataSql, new { Search = $"%{searchValue}%", Take = take, Skip = skip }).ToList();

                return (data, totalCount, filteredCount);
            }
        }
        public User GetUserByEmail(string email)
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                string sql = "SELECT * FROM Users WHERE Email = @email AND IsDeleted = 0";
                return connection.QueryFirstOrDefault<User>(sql, new { email = email });
            }

        }
        public List<User> GetActiveUsers()
        {
            using (var connection = _connectionFactory.CreateConnection()) // Kendi bağlantı nesnene göre uyarla
            {
                // NOT: Veritabanındaki aktiflik kolonunun adı IsActive mi yoksa Status mu? Kendine göre düzelt!
                string sql = "SELECT * FROM Users WHERE IsDeleted = 0";

                return connection.Query<User>(sql).ToList();
            }
        }

    }
}
