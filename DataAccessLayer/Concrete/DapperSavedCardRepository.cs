using DataAccessLayer.Abstract;
using EntitiyLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Concrete
{
    public class DapperSavedCardRepository : DapperGenericRepository<SavedCard>, ISavedCardDal
    {
        public DapperSavedCardRepository(DbConnectionFactory connectionFactory) : base(connectionFactory)
        {
        }
    }
}
