using EntitiyLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Abstract
{
    public interface IMenuDal : IGenericDal<Menu>
    {
        List<Menu> GetMenusByRoleAndArea(int roleId, string area);
        List<Menu> GetAllMenus(); 
        List<int> GetAssignedMenuIdsByRole(int roleId); 
        void AssignRoleMenus(int roleId, List<int> menuIds);
    }
}
