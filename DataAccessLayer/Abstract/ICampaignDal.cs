using EntitiyLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Abstract
{
    public interface ICampaignDal : IGenericDal<Campaign>
    {
        public Campaign GetActiveCampaign();
        (List<Campaign> Data, int TotalCount, int FilteredCount) GetCampaignsServerSide(string searchValue, int skip, int take);
        public void SoftDelete(int id);
        public void DeactivateOtherCampaigns(int? excludeId = null);
        public int GetActiveCampaignCount();
        public void Update(Campaign campaign);
        public void Insert(Campaign campaign);
    }
}
