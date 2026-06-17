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
    public class SavedCardManager : ISavedCardService
    {
        private readonly ISavedCardDal _savedCardDal;

        public SavedCardManager(ISavedCardDal savedCardDal)
        {
            _savedCardDal = savedCardDal;
        }

        public void TAdd(SavedCard t)
        {
            _savedCardDal.Insert(t);
        }

        public void TDelete(SavedCard t)
        {
            t.Status = false;
            _savedCardDal.Update(t);
        }

        public SavedCard TGetByID(int id)
        {
            return _savedCardDal.GetById(id);
        }

        public List<SavedCard> TGetList()
        {
            return _savedCardDal.GetAll().Where(x=>x.Status==true).ToList();
        }

        public void TUpdate(SavedCard t)
        {
            _savedCardDal.Update(t);
        }
    }
}
