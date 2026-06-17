using EntitiyLayer.DTOs;
using EntitiyLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Abstract
{
    public interface ICardService: IGenericService<Card>
    {
        public int TGetActiveCardCount(int userId);
        Card TGetCardWithUser(int id);
        List<Card> TGetCardsByUserId(int userId);
        public void TAddBalanceToCard(int cardId, decimal amount,string description);
        public decimal TGetTotalBalanceByUserId(int userId);
        public List<TransactionHistoryDto> TGetAllTransactionsForAdmin();
        public List<TransactionHistoryDto> TGetTransactionsByUserId(int userId);
        public void TTransferMoneyBetweenCards(int senderCardId, int receiverCardId, decimal amount);
        public void TDeductBalanceFromCard(int cardId, decimal amount);
        public List<Card> TGetAllCardsWithUsers();
        public Card TGetCardByCardNumber(string cardNumber);
        public List<Card> TGetCardsForAutoLoad();
        public void TUpdateAutoLoadStatus(int cardId, bool status);
    }
}
