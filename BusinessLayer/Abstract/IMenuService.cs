using EntitiyLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Abstract
{
    public interface IMenuService : IGenericService<Menu>
    {
        List<Menu> TGetMenusByRoleAndArea(int roleId, string area);
        List<Menu> TGetAllMenus();
        List<int> TGetAssignedMenuIdsByRole(int roleId);
        void TAssignRoleMenus(int roleId, List<int> menuIds);
    }
}
