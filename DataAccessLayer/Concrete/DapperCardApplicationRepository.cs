using DataAccessLayer.Abstract;
using EntitiyLayer.Entities;
using Dapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Concrete
{
    public class DapperCardApplicationRepository : DapperGenericRepository<CardApplication>, ICardApplicationDal
    {
        public DapperCardApplicationRepository(DbConnectionFactory connectionFactory) : base(connectionFactory)
        {
        }

        public List<CardApplication> GetAllApplicationsWithUser()
        {
            var query = @"SELECT ca.*, u.* FROM CardApplications ca 
                          INNER JOIN Users u ON ca.UserId = u.Id 
                          ORDER BY ca.ApplicationDate DESC";

            using (var connection = _connectionFactory.CreateConnection())
            {
                var list = connection.Query<CardApplication, User, CardApplication>(
                    query,
                    (application, user) =>
                    {
                        application.User = user;
                        return application;
                    },
                    splitOn: "Id" 
                ).ToList();

                return list;
            }
        }
        public List<CardApplication> GetApplicationsByUserId(int userId)
        {
            var query = "SELECT * FROM CardApplications WHERE UserId = @UserId ORDER BY ApplicationDate DESC";
            using (var connection = _connectionFactory.CreateConnection())
            {
                return connection.Query<CardApplication>(query, new { UserId = userId }).ToList();
            }
        }
        public (List<CardApplication> Data, int TotalCount, int FilteredCount) GetApplicationsServerSide(string searchValue, int skip, int take)
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                int totalCount = connection.ExecuteScalar<int>("SELECT COUNT(*) FROM CardApplications");
                string searchCondition = "";

                if (!string.IsNullOrEmpty(searchValue))
                {
                    searchCondition = " WHERE FirstName LIKE @Search OR LastName LIKE @Search OR CardName LIKE @Search";
                }

                string countFilteredSql = $"SELECT COUNT(*) FROM CardApplications {searchCondition}";
                int filteredCount = connection.ExecuteScalar<int>(countFilteredSql, new { Search = $"%{searchValue}%" });

                string dataSql = $@"SELECT * FROM CardApplications {searchCondition} 
                           ORDER BY ApplicationDate DESC 
                           LIMIT @Take OFFSET @Skip";

                var data = connection.Query<CardApplication>(dataSql, new { Search = $"%{searchValue}%", Take = take, Skip = skip }).ToList();

                return (data, totalCount, filteredCount);
            }
        }
    }
}
