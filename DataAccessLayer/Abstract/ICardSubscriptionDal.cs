using EntitiyLayer.DTOs;
using EntitiyLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Abstract
{
    public interface ICardSubscriptionDal : IGenericDal<CardSubscription>
    {
        CardSubscription GetActiveSubscription(int cardId);
        public List<SubscriptionDetailDto> GetSubscriptionsByUserId(int userId);
        public (List<SubscriptionDetailDto> Data, int TotalCount, int FilteredCount) GetUserSubscriptionsServerSide(int userId, string searchValue, int skip, int take);


    }
}
