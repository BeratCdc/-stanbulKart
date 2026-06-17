using EntitiyLayer.DTOs;
using EntitiyLayer.Entities;
using Iyzipay.Model.V2.Subscription;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Abstract
{
    public interface ICardSubscriptionService : IGenericService<CardSubscription>
    {
        public (bool IsSuccess, string Message) TBuySubscription(int userId, int cardId, int packageId);
        CardSubscription TGetActiveSubscriptionByCardId(int cardId);
        public List<SubscriptionDetailDto> TGetSubscriptionsByUserId(int userId);
        void TDeactivateExpiredSubscriptions();
        public (List<SubscriptionDetailDto> Data, int TotalCount, int FilteredCount) TGetUserSubscriptionsServerSide(int userId, string searchValue, int skip, int take);



    }
}
