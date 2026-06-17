using EntitiyLayer.DTOs;
using EntitiyLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Abstract
{
    public interface ICardDal:IGenericDal<Card>
    {
        public int GetActiveCardCount(int userId);
        Card GetCardWithUser(int id);
        public List<Card> GetCardsByUserId(int userId);
        public void AddBalanceToCard(int cardId, decimal amount, decimal promoAmount, string description);
        public decimal GetTotalBalanceByUserId(int userId);
        public List<TransactionHistoryDto> GetAllTransactionsForAdmin();
        public List<TransactionHistoryDto> GetTransactionsByUserId(int userId);
        public void TransferMoneyBetweenCards(int senderCardId, int receiverCardId, decimal amount);
        public void DeductBalanceFromCard(int cardId, decimal amount);
        public List<Card> GetAllCardsWithUsers();
        public Card GetCardByCardNumber(string cardNumber);
        public List<Card> GetCardsForAutoLoad();
        public void UpdateAutoLoadStatus(int cardId, bool status);
    }
}
