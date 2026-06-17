using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Dapper;
using Microsoft.Data.Sqlite;
using System.Threading.Tasks;

namespace PresentationLayer.ViewComponents
{
    public class CashbackBalanceViewComponent : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            decimal cashbackBalance = 0;            
            var userIdString = HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (int.TryParse(userIdString, out int userId))
            {                
                string connectionString = "Data Source=Istanbulkart.db;"; // Kendi yolunu yaz
                using (var connection = new SqliteConnection(connectionString))
                {
                    string sql = "SELECT CashbackBalance FROM Users WHERE Id = @Id";
                    cashbackBalance = await connection.QueryFirstOrDefaultAsync<decimal>(sql, new { Id = userId });
                }
            }
            return View(cashbackBalance);
        }
    }
}