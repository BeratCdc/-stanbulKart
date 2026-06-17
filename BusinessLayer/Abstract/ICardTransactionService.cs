using EntitiyLayer.DTOs;
using EntitiyLayer.Entities;

namespace BusinessLayer.Abstract
{
    public interface ICardTransactionService : IGenericService<CardTransaction>
    {
        void TInsert(CardTransaction cardTransaction);
        (List<TransactionHistoryDto> Data, int TotalCount, int FilteredCount) TGetTransactionsServerSide(int userId, string searchValue, int skip, int take);
    }
}
