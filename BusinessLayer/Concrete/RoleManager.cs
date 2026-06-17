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
    public class RoleManager : IRoleService
    {
        private readonly IRoleDal _roleDal;

        public RoleManager(IRoleDal roleDal)
        {
            _roleDal = roleDal;
        }
        public List<Role> GetRoles()
        {
            return _roleDal.GetAll();
        }

        public void TAdd(Role t)
        {
            _roleDal.Insert(t);
        }

        public void TDelete(Role t)
        {
            _roleDal.Delete(t);
        }

        public Role TGetByID(int id)
        {
            return _roleDal.GetById(id);
        }

        public List<Role> TGetList()
        {
            return _roleDal.GetAll();
        }

        public void TUpdate(Role t)
        {
            _roleDal.Update(t);
        }
    }
}
