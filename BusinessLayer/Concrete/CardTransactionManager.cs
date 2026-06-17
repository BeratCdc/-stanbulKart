using BusinessLayer.Abstract;
using DataAccessLayer.Abstract;
using EntitiyLayer.DTOs;
using EntitiyLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Concrete
{
    public class CardTransactionManager : ICardTransactionService
    {
        private readonly ICardTransactionDal _cardTransactionDal;

        public CardTransactionManager(ICardTransactionDal cardTransactionDal)
        {
            _cardTransactionDal = cardTransactionDal;
        }
        public void TInsert(CardTransaction cardTransaction)
        {
            _cardTransactionDal.Insert(cardTransaction);
        }

        public (List<TransactionHistoryDto> Data, int TotalCount, int FilteredCount) TGetTransactionsServerSide(int userId, string searchValue, int skip, int take)
        {
            return _cardTransactionDal.GetTransactionsServerSide(userId, searchValue, skip, take);
        }

        public void TAdd(CardTransaction t)
        {
            _cardTransactionDal.Insert(t);
        }

        public void TDelete(CardTransaction t)
        {
            _cardTransactionDal.Delete(t);
        }

        public void TUpdate(CardTransaction t)
        {
            _cardTransactionDal.Update(t);
        }

        public List<CardTransaction> TGetList()
        {
            return _cardTransactionDal.GetAll();
        }

        public CardTransaction TGetByID(int id)
        {
            return _cardTransactionDal.GetById(id);
        }
    }
}
