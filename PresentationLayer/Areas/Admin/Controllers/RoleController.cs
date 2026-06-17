using BusinessLayer.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace PresentationLayer.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class RoleController : Controller
    {
        private readonly IRoleService _roleService;
        private readonly IMenuService _menuService;

        public RoleController(IRoleService roleService, IMenuService menuService)
        {
            _roleService = roleService;
            _menuService = menuService;
        }

        public IActionResult Index()
        {
            var roles = _roleService.TGetList();
            ViewBag.Menus = _menuService.TGetAllMenus();
            return View(roles);
        }
        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        public IActionResult Create(EntitiyLayer.Entities.Menu menu)
        {
            menu.IsActive = true;
            _menuService.TAdd(menu);
            return RedirectToAction("Index", "Role");
        }
        [HttpGet]
        public IActionResult EditMenu(int id)
        {
            var value = _menuService.TGetByID(id);
            return View(value);
        }

        [HttpPost]
        public IActionResult EditMenu(EntitiyLayer.Entities.Menu menu)
        {
            menu.IsActive = true;
            _menuService.TUpdate(menu);
            return RedirectToAction("Index");
        }
        public IActionResult Delete(int id)
        {
            var menu = _menuService.TGetByID(id);
            if (menu != null)
            {
                // Veritabanından TDelete ile SİLMİYORUZ! Sadece pasife çekip güncelliyoruz.
                menu.IsActive = false;
                _menuService.TUpdate(menu);
            }

            return RedirectToAction("Index", "Role", new { area = "Admin" });
        }
    }
}