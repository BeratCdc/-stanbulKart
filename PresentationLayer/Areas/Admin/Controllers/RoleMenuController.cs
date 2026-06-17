using BusinessLayer.Abstract;
using BusinessLayer.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace PresentationLayer.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class RoleMenuController : Controller
    {
        private readonly IMenuService _menuService;
        private readonly IRoleService _roleService;

        public RoleMenuController(IMenuService menuService, IRoleService roleService)
        {
            _menuService = menuService;
            _roleService = roleService;
        }
        [HttpGet]
        public IActionResult AssignMenu(int id)
        {
            var role = _roleService.TGetByID(id); // Rolü çek (RoleId ile adını öğrenmek için)
            var allMenus = _menuService.TGetAllMenus();
            var assignedMenuIds = _menuService.TGetAssignedMenuIdsByRole(id);

            // KRİTİK FİLTRELEME BURADA:
            // Eğer rol Admin ise sadece Admin menülerini, değilse sadece User menülerini filtrele
            var filteredMenus = role.RoleName == "Admin" || role.RoleName == "TransferApprover"
                                ? allMenus.Where(x => x.Area == "Admin").ToList()
                                : allMenus.Where(x => x.Area == "User").ToList();

            var model = filteredMenus.Select(menu => new RoleMenuAssignDto
            {
                MenuId = menu.Id,
                MenuTitle = menu.Title,
                Area = menu.Area,
                IsAssigned = assignedMenuIds.Contains(menu.Id)
            }).ToList();

            ViewBag.RoleId = id;
            ViewBag.RoleName = role.RoleName;
            return View(model);
        }

        // 2. KAYDETME (POST)
        [HttpPost]
        public IActionResult AssignMenu(int roleId, List<RoleMenuAssignDto> model)
        {
            // Model'in içinden SADECE işaretlenmiş (IsAssigned == true) olanların ID'lerini filtrele
            var selectedMenuIds = model.Where(x => x.IsAssigned).Select(x => x.MenuId).ToList();

            // Veritabanına yolla ve işlemi bitir!
            _menuService.TAssignRoleMenus(roleId, selectedMenuIds);
            
            // İşlem bitince Rollerin listelendiği sayfaya geri dön (Kendi action ismine göre düzenle)
            return RedirectToAction("Index", "Role");
        }
    }
}
