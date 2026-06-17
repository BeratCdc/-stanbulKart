using EntitiyLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Abstract
{
    public interface IUserService: IGenericService<User>
    {
        public User TGetByInput(string input);
        public void TChangeUserPassword(int userId, string newPassword);
        public void TUpdateUserProfile(User user);
        public (List<User> Data, int TotalCount, int FilteredCount) TGetUsersServerSide(string searchValue, int skip, int take);
        User TGetUserByEmail(string email);
        List<User> TGetActiveUsers();
    }
}
