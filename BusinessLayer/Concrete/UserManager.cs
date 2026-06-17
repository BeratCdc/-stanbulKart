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
    public class UserManager : IUserService
    {
        private readonly IUserDal _userDal;

        public UserManager(IUserDal userDal)
        {
            _userDal = userDal;
        }

        public void TChangeUserPassword(int userId, string newPassword)
        {
            _userDal.ChangeUserPassword(userId, newPassword);
        }

        public void TAdd(User t)
        {
            t.Password=BCrypt.Net.BCrypt.HashPassword(t.Password);
            _userDal.Insert(t);
        }

        public void TDelete(User t)
        {
            if (t == null)
            {
                throw new ArgumentNullException(nameof(t), "Silinmek istenen kullanıcı bulunamadı.");
            }
            t.IsDeleted = true;
            _userDal.Update(t);
        }

        public User TGetByID(int id)
        {
            return _userDal.GetById(id);
        }

        public User TGetByInput(string input)
        {
            return _userDal.GetByEmailOrIdentity(input);
        }

        public List<User> TGetList()
        {
            return _userDal.GetAll();
        }

        public void TUpdate(User t)
        {
            _userDal.Update(t);
        }

        public void TUpdateUserProfile(User user)
        {
            _userDal.UpdateUserProfile(user);
        }

        public (List<User> Data, int TotalCount, int FilteredCount) TGetUsersServerSide(string searchValue, int skip, int take)
        {
            return _userDal.GetUsersServerSide(searchValue, skip, take);
        }

        public User TGetUserByEmail(string email)
        {
             return _userDal.GetUserByEmail(email);
        }

        public List<User> TGetActiveUsers()
        {
            return _userDal.GetActiveUsers();
        }
    }
}
