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
    public class CardApplicationManager : ICardApplicationService
    {
        private readonly ICardApplicationDal _cardApplicationDal;

        public CardApplicationManager(ICardApplicationDal cardApplicationDal)
        {
            _cardApplicationDal = cardApplicationDal;
        }

        public void TAdd(CardApplication t)
        {
            _cardApplicationDal.Insert(t);
        }

        public void TDelete(CardApplication t)
        {
            _cardApplicationDal.Delete(t);
        }

        public List<CardApplication> TGetAllApplicationsWithUser()
        {
            return _cardApplicationDal.GetAllApplicationsWithUser();
        }

        public List<CardApplication> TGetApplicationsByUserId(int userId)
        {
            return _cardApplicationDal.GetApplicationsByUserId(userId);
        }

        public CardApplication TGetByID(int id)
        {
            return _cardApplicationDal.GetById(id);
        }

        public List<CardApplication> TGetList()
        {
            return _cardApplicationDal.GetAll();
        }

        public void TUpdate(CardApplication t)
        {
            _cardApplicationDal.Update(t);
        }
        public (List<CardApplication> Data, int TotalCount, int FilteredCount) TGetApplicationsServerSide(string searchValue, int skip, int take)
        {
            // Hiçbir koşul yok, doğrudan DAL'a paslıyoruz
            return _cardApplicationDal.GetApplicationsServerSide(searchValue, skip, take);
        }
    }
}
