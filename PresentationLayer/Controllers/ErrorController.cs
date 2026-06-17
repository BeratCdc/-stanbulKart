using Microsoft.AspNetCore.Mvc;

namespace PresentationLayer.Controllers
{
    public class ErrorController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult PageNotFound()
        {
            return View();
        }
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
