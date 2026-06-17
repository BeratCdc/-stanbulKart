using Dapper;
using DataAccessLayer.Abstract;
using EntitiyLayer.Entities;
using System.Collections.Generic;
using System.Linq;

namespace DataAccessLayer.Concrete
{
    public class DapperMenuRepository : DapperGenericRepository<Menu>, IMenuDal
    {
        public DapperMenuRepository(DbConnectionFactory connectionFactory) : base(connectionFactory)
        {
        }

        public void AssignRoleMenus(int roleId, List<int> menuIds)
        {
            using var connection = _connectionFactory.CreateConnection();
            connection.Open();
            using var transaction = connection.BeginTransaction();

            try
            {
                // 1. Önce bu role ait eski yetkilerin tamamını sil
                connection.Execute("DELETE FROM RoleMenus WHERE RoleId = @RoleId", new { RoleId = roleId }, transaction);

                // 2. Eğer yeni menüler seçilmişse, onları tek tek ekle
                if (menuIds != null && menuIds.Any())
                {
                    string insertQuery = "INSERT INTO RoleMenus (RoleId, MenuId) VALUES (@RoleId, @MenuId)";
                    foreach (var menuId in menuIds)
                    {
                        connection.Execute(insertQuery, new { RoleId = roleId, MenuId = menuId }, transaction);
                    }
                }

                // 3. İşlemleri onayla ve veritabanına yaz
                transaction.Commit();
            }
            catch
            {
                // Hata olursa hiçbir şeyi silme/ekleme, işlemi geri al (Güvenlik)
                transaction.Rollback();
                throw;
            }
        }

        public List<Menu> GetAllMenus()
        {
            using var connection = _connectionFactory.CreateConnection();
            string query = "SELECT * FROM Menus WHERE IsActive = 1 ORDER BY Area, SortOrder";
            return connection.Query<Menu>(query).ToList();
        }

        public List<int> GetAssignedMenuIdsByRole(int roleId)
        {
            using var connection = _connectionFactory.CreateConnection();
            string query = "SELECT MenuId FROM RoleMenus WHERE RoleId = @RoleId";
            return connection.Query<int>(query, new { RoleId = roleId }).ToList(); ;
        }

        public List<Menu> GetMenusByRoleAndArea(int roleId, string area)
        {
            using var connection = _connectionFactory.CreateConnection();

            // İŞTE RBAC MİMARİSİNİN KALBİ OLAN SORGUMUZ
            string query = @"
                SELECT m.* FROM Menus m
                INNER JOIN RoleMenus rm ON m.Id = rm.MenuId
                WHERE rm.RoleId = @RoleId 
                  AND m.Area = @Area 
                  AND m.IsActive = 1
                ORDER BY m.SortOrder";

            return connection.Query<Menu>(query, new { RoleId = roleId, Area = area }).ToList();
        }
    }
}