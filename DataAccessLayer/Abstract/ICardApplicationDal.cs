using EntitiyLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Abstract
{
    public interface ICardApplicationDal : IGenericDal<CardApplication>
    {
        List<CardApplication> GetApplicationsByUserId(int userId);        
        List<CardApplication> GetAllApplicationsWithUser();
        public (List<CardApplication> Data, int TotalCount, int FilteredCount) GetApplicationsServerSide(string searchValue, int skip, int take);

    }
}
