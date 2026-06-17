using EntitiyLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Abstract
{
    public interface ISubscriptionPackageDal : IGenericDal<SubscriptionPackage>
    {
        List<SubscriptionPackage> GetActivePackages();

    }
}
