using EntitiyLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Abstract
{
    public interface ICampaignService
    {
        public Campaign TGetActiveCampaign();
        (List<Campaign> Data, int TotalCount, int FilteredCount) TGetCampaignsServerSide(string searchValue, int skip, int take);
        public void TSoftDelete(int id);
        public void TDeactivateOtherCampaigns(int? excludeId = null);
        public int TGetActiveCampaignCount();
        public void UpdateCampaign(Campaign campaign);
        public (bool Success, string Message) AddCampaign(Campaign campaign);
        public Campaign GetCampaignById(int id);
    }
}
