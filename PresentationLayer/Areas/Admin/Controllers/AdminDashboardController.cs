using BusinessLayer.Abstract;
using EntitiyLayer.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using PresentationLayer.Models;

namespace PresentationLayer.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class AdminDashboardController : Controller
    {
        private readonly IStatisticService _statisticService;
        private readonly IMemoryCache _memoryCache;

        public AdminDashboardController(IStatisticService statisticService, IMemoryCache memoryCache)
        {
            _statisticService = statisticService;
            _memoryCache = memoryCache;
        }

        public IActionResult Index()
        {
            if (!_memoryCache.TryGetValue("DashboardStats", out DashboardStatsDto stats))
            {
                stats = _statisticService.TGetDashboardStatistics();
                var cacheOptions = new MemoryCacheEntryOptions()
                .SetAbsoluteExpiration(TimeSpan.FromMinutes(10))
                .SetPriority(CacheItemPriority.High);
                _memoryCache.Set("DashboardStats", stats, cacheOptions);
            }
            var last5Transactions = _statisticService.TGetLast5Transactions();
            var model = new DashboardViewModel
            {
                LastTransactions = last5Transactions,
                Stats = stats
            };
            return View(model);
        }
    }
}
