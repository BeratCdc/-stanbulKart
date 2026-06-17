using EntitiyLayer.DTOs;
using EntitiyLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Abstract
{
    public interface ICardTransactionDal : IGenericDal<CardTransaction>
    {
        void Insert(CardTransaction cardTransaction);
        (List<TransactionHistoryDto> Data, int TotalCount, int FilteredCount) GetTransactionsServerSide(int userId, string searchValue, int skip, int take);
    }
}
