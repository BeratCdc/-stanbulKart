using BusinessLayer.Abstract;
using DataAccessLayer.Abstract;
using EntitiyLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Concrete
{
    public class MenuManager : IMenuService
    {
        private readonly IMenuDal _menuDal;

        public MenuManager(IMenuDal menuDal)
        {
            _menuDal = menuDal;
        }

        public void TAdd(Menu t)
        {
            _menuDal.Insert(t);
        }

        public void TAssignRoleMenus(int roleId, List<int> menuIds)
        {
            _menuDal.AssignRoleMenus(roleId, menuIds);
        }

        public void TDelete(Menu t)
        {
            _menuDal.Delete(t);
        }

        public List<Menu> TGetAllMenus()
        {
            return _menuDal.GetAllMenus();
        }

        public List<int> TGetAssignedMenuIdsByRole(int roleId)
        {
            return _menuDal.GetAssignedMenuIdsByRole(roleId);
        }

        public Menu TGetByID(int id)
        {
            return _menuDal.GetById(id);
             
        }

        public List<Menu> TGetList()
        {
            return _menuDal.GetAll();
        }

        public List<Menu> TGetMenusByRoleAndArea(int roleId, string area)
        {
            return _menuDal.GetMenusByRoleAndArea(roleId, area);
        }

        public void TUpdate(Menu t)
        {
            _menuDal.Update(t);
        }
    }
}
