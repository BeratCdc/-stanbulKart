using DataAccessLayer.Abstract;
using EntitiyLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Abstract
{
    public interface INotificationService : IGenericDal<Notification>
    {
        public List<Notification> TGetUnreadNotificationsByUserId(int userId);
        public List<Notification> TGetAllNotificationsByUserId(int userId);

    }
}
