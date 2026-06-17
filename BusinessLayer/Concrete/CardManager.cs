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
    public class CardManager : ICardService
    {
        private readonly ICardDal _cardDal;
        private readonly ICampaignDal _campaignDal;

        public CardManager(ICardDal cardDal, ICampaignDal campaignDal)
        {
            _cardDal = cardDal;
            _campaignDal = campaignDal;
        }

        public void TAddBalanceToCard(int cardId, decimal amount, string description = "Sistem Yöneticisi (Admin) tarafından bakiye yüklendi.")
        {
            Campaign activeCampaign = _campaignDal.GetActiveCampaign();           
            decimal promoAmount = CalculateCashback(amount, activeCampaign);
            _cardDal.AddBalanceToCard(cardId, amount, promoAmount, description);
        }
        private decimal CalculateCashback(decimal amount, Campaign campaign)
        {            
            if (campaign == null || !campaign.IsActive)
                return 0;            
            if (amount >= campaign.MinDepositAmount)
            {                
                decimal promo = amount * (campaign.RewardPercentage / 100m);                
                return promo > campaign.MaxRewardLimit ? campaign.MaxRewardLimit : promo;
            }

            return 0;
        }

        public void TAdd(Card t)
        {
            _cardDal.Insert(t);
        }

        public void TDelete(Card t)
        {
            t.IsActive = false;            
            _cardDal.Update(t);
        }

        public Card TGetByID(int id)
        {
            return _cardDal.GetById(id);
        }

        public List<Card> TGetCardsByUserId(int userId)
        {
            return _cardDal.GetCardsByUserId(userId);
        }

        public Card TGetCardWithUser(int id)
        {
            return _cardDal.GetCardWithUser(id);
        }

        public List<Card> TGetList()
        {
            return _cardDal.GetAll();
        }

        public void TUpdate(Card t)
        {
            _cardDal.Update(t);
        }

        public decimal TGetTotalBalanceByUserId(int userId)
        {
            return _cardDal.GetTotalBalanceByUserId(userId);
        }

        public List<TransactionHistoryDto> TGetAllTransactionsForAdmin()
        {
            return _cardDal.GetAllTransactionsForAdmin();
        }

        public void TTransferMoneyBetweenCards(int senderCardId, int receiverCardId, decimal amount)
        {
            _cardDal.TransferMoneyBetweenCards(senderCardId, receiverCardId, amount);
        }

        public void TDeductBalanceFromCard(int cardId, decimal amount)
        {
            _cardDal.DeductBalanceFromCard(cardId, amount);
        }

        public List<Card> TGetAllCardsWithUsers()
        {
            return _cardDal.GetAllCardsWithUsers();
        }

        public Card TGetCardByCardNumber(string cardNumber)
        {
            return _cardDal.GetCardByCardNumber(cardNumber);
        }

        public List<Card> TGetCardsForAutoLoad()
        {
            return _cardDal.GetCardsForAutoLoad();
        }
        public void TUpdateAutoLoadStatus(int cardId, bool status)
        {
            _cardDal.UpdateAutoLoadStatus(cardId, status);
        }

        public List<TransactionHistoryDto> TGetTransactionsByUserId(int userId)
        {
            return _cardDal.GetTransactionsByUserId(userId);
        }

        public int TGetActiveCardCount(int userId)
        {
            return _cardDal.GetActiveCardCount(userId);
        }
    }
}
