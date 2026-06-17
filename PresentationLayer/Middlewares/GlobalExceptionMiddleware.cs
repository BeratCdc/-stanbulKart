using Dapper;
using Microsoft.Data.Sqlite;

namespace PresentationLayer.Middlewares
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;
        private readonly IConfiguration _configuration;

        public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger, IConfiguration configuration)
        {
            _next = next;
            _logger = logger;
            _configuration = configuration;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"[KRİTİK HATA] {context.Request.Path} adresinde hata oluştu!");
                await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            string connectionString = _configuration.GetConnectionString("DefaultConnection");

            try
            {
                using (var connection = new SqliteConnection(connectionString))
                {
                    string query = @"INSERT INTO Logs (Date, Thread, Level, Logger, Message, Exception) 
                             VALUES (@Date, @Thread, @Level, @Logger, @Message, @Exception)";

                    await connection.ExecuteAsync(query, new
                    {
                        Date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                        Thread = Environment.CurrentManagedThreadId.ToString(),
                        Level = "ERROR",
                        Logger = "GlobalExceptionMiddleware",
                        Message = exception.Message,
                        Exception = exception.StackTrace
                    });
                }
            }
            catch (Exception dbEx)
            {
                Console.WriteLine($"DB LOGLAMA HATASI: {dbEx.Message}");
            }
            context.Response.Redirect("/Error/Index");
        }
    }
}
