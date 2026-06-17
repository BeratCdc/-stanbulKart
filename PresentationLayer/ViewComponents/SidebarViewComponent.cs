using BusinessLayer.Abstract;
using EntitiyLayer.Entities;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace PresentationLayer.ViewComponents
{
    public class SidebarViewComponent : ViewComponent
    {
        private readonly IMenuService _menuService;
        private readonly IUserService _userService;

        public SidebarViewComponent(IMenuService menuService, IUserService userService)
        {
            _menuService = menuService;
            _userService = userService;
        }

        public IViewComponentResult Invoke(string areaName)
        {
            var userEmail = ((ClaimsIdentity)User.Identity).FindFirst(ClaimTypes.Email)?.Value;

            if (string.IsNullOrEmpty(userEmail))
                return View(new List<Menu>());

            var user = _userService.TGetByInput(userEmail);

            if (user == null)
                return View(new List<Menu>());

            int roleId = user.RoleId;

            // 2. DEĞİŞİKLİK: Sabit "Admin" yazısını sildik, yerine dışarıdan gelen 'areaName' değişkenini yazdık!
            var menus = _menuService.TGetMenusByRoleAndArea(roleId, areaName);

            return View(menus);
        }
    }
}
