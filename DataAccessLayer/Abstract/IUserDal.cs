using DataAccessLayer.Concrete;
using EntitiyLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Abstract
{
    public interface IUserDal: IGenericDal<User>
    {
        public User GetByEmailOrIdentity(string input);
        public void ChangeUserPassword(int userId, string newPassword);
        public void UpdateUserProfile(User user);
        public (List<User> Data, int TotalCount, int FilteredCount) GetUsersServerSide(string searchValue, int skip, int take);
        User GetUserByEmail(string email);
        List<User> GetActiveUsers();
    }
}
