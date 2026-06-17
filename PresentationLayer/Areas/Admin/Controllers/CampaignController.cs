using BusinessLayer.Abstract;
using EntitiyLayer.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PresentationLayer.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
    public class CampaignController : Controller
    {
        private readonly ICampaignService _campaignService;

        public CampaignController(ICampaignService campaignService)
        {
            _campaignService = campaignService;
        }

        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public IActionResult GetCampaignsData()
        {
            var draw = Request.Form["draw"].FirstOrDefault();
            var start = Request.Form["start"].FirstOrDefault();
            var length = Request.Form["length"].FirstOrDefault();
            var searchValue = Request.Form["search[value]"].FirstOrDefault();

            int pageSize = length != null ? Convert.ToInt32(length) : 10;
            int skip = start != null ? Convert.ToInt32(start) : 0;

            var result = _campaignService.TGetCampaignsServerSide(searchValue, skip, pageSize);

            return Json(new
            {
                draw = draw,
                recordsTotal = result.TotalCount,
                recordsFiltered = result.FilteredCount,
                data = result.Data
            });
        }
        [HttpPost]
        public IActionResult Create(Campaign campaign)
        {
            // Business katmanındaki kurallarımız (Max 4 limit vs.) çalışacak
            var result = _campaignService.AddCampaign(campaign);
            // Result'tan dönen Success (bool) ve Message (string) değerlerini View'a yolluyoruz
            return Json(new { success = result.Success, message = result.Message });
        }
        [HttpGet]
        public IActionResult GetCampaign(int id)
        {
            var data = _campaignService.GetCampaignById(id);
            return Json(data);
        }
        [HttpPost]
        public IActionResult Update(Campaign campaign)
        {
            _campaignService.UpdateCampaign(campaign);
            return Json(new { success = true, message = "Kampanya başarıyla güncellendi." });
        }

        // 4. SOFT DELETE (SİLME)
        [HttpPost]
        public IActionResult Delete(int id)
        {
            _campaignService.TSoftDelete(id);
            return Json(new { success = true, message = "Kampanya başarıyla silindi." });
        }
    }
}
