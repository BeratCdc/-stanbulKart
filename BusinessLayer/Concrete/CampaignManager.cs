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
    public class CampaignManager : ICampaignService
    {
        private readonly ICampaignDal _campaignDal;

        public CampaignManager(ICampaignDal campaignDal)
        {
            _campaignDal = campaignDal;
        }

        public void TDeactivateOtherCampaigns(int? excludeId = null)
        {
            _campaignDal.DeactivateOtherCampaigns(excludeId);
        }

        public Campaign TGetActiveCampaign()
        {
            return _campaignDal.GetActiveCampaign();
        }

        public int TGetActiveCampaignCount()
        {
            return _campaignDal.GetActiveCampaignCount();
        }

        public (List<Campaign> Data, int TotalCount, int FilteredCount) TGetCampaignsServerSide(string searchValue, int skip, int take)
        {
            return _campaignDal.GetCampaignsServerSide(searchValue, skip, take);
        }

        public void TSoftDelete(int id)
        {
            _campaignDal.SoftDelete(id);
        }

        public void UpdateCampaign(Campaign campaign)
        {
            // Eğer admin mevcut bir kampanyayı düzenleyip "Aktif" yaptıysa, diğerlerini pasife çek
            if (campaign.IsActive)
            {
                // Kendisini (campaign.Id) hariç tutarak diğerlerini pasif yapıyoruz
                _campaignDal.DeactivateOtherCampaigns(campaign.Id);
            }

            _campaignDal.Update(campaign);
        }

        public (bool Success, string Message) AddCampaign(Campaign campaign)
        {
            if (_campaignDal.GetActiveCampaignCount() >= 4)
            {
                return (false, "Sisteme en fazla 4 adet kampanya eklenebilir!");
            }
            if (campaign.IsActive)
            {
                _campaignDal.DeactivateOtherCampaigns(); 
            }
            _campaignDal.Insert(campaign);
            return (true, "Kampanya başarıyla eklendi.");
        }
        public Campaign GetCampaignById(int id)
        {
            return _campaignDal.GetById(id);
        }

    }
}
