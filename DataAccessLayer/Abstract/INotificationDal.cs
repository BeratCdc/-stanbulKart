using EntitiyLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Abstract
{
    public interface INotificationDal : IGenericDal<Notification>
    {
        List<Notification> GetUnreadNotificationsByUserId(int userId);
        public List<Notification> GetAllNotificationsByUserId(int userId);
    }
}
