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
    public class SubscriptionPackageManager : ISubscriptionPackageService
    {
        private readonly ISubscriptionPackageDal _subscriptionPackageDal;

        public SubscriptionPackageManager(ISubscriptionPackageDal subscriptionPackageDal)
        {
            _subscriptionPackageDal = subscriptionPackageDal;
        }

        public void TAdd(SubscriptionPackage t)
        {
            _subscriptionPackageDal.Insert(t);
        }

        public void TDelete(SubscriptionPackage t)
        {
            _subscriptionPackageDal.Delete(t);
        }

        public List<SubscriptionPackage> TGetActivePackages()
        {
            return _subscriptionPackageDal.GetActivePackages();
        }

        public SubscriptionPackage TGetByID(int id)
        {
            return _subscriptionPackageDal.GetById(id);
        }

        public List<SubscriptionPackage> TGetList()
        {
            return _subscriptionPackageDal.GetAll();
        }

        public void TUpdate(SubscriptionPackage t)
        {
            _subscriptionPackageDal.Update(t);
        }
    }
}
