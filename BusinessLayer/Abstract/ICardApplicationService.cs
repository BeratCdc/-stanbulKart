using EntitiyLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Abstract
{
    public interface ICardApplicationService : IGenericService<CardApplication>
    {
        List<CardApplication> TGetApplicationsByUserId(int userId);
        List<CardApplication> TGetAllApplicationsWithUser();
        (List<CardApplication> Data, int TotalCount, int FilteredCount) TGetApplicationsServerSide(string searchValue, int skip, int take);


    }
}
