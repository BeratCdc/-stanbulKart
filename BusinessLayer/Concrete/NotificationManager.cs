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
    public class NotificationManager : INotificationService
    {
        private readonly INotificationDal _notificationDal;

        public NotificationManager(INotificationDal notificationDal)
        {
            _notificationDal = notificationDal;
        }

        public void Delete(Notification t)
        {
            _notificationDal.Delete(t);
        }

        public List<Notification> GetAll()
        {
            return _notificationDal.GetAll();
        }

        public Notification GetById(int id)
        {
            return _notificationDal.GetById(id);             
        }

        public void Insert(Notification t)
        {
            _notificationDal.Insert(t);
        }

        public List<Notification> TGetAllNotificationsByUserId(int userId)
        {
            return _notificationDal.GetAllNotificationsByUserId(userId);
        }

        public List<Notification> TGetUnreadNotificationsByUserId(int userId)
        {
            return _notificationDal.GetUnreadNotificationsByUserId(userId);
        }

        public void Update(Notification t)
        {
            _notificationDal.Update(t);
        }
    }
}
