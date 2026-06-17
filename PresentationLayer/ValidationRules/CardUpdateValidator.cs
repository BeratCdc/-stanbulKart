using BusinessLayer.DTOs;
using EntitiyLayer.Enums;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PresentationLayer.ValidationRules
{
    public class CardUpdateValidator : AbstractValidator<CardUpdateDto>
    {
        public CardUpdateValidator()
        {
            RuleFor(x => x.CardName).NotEmpty().WithMessage("Kart adı boş olamaz.");
            RuleFor(x => x.CardHolderName).NotEmpty().WithMessage("Ad boş olamaz.");
            RuleFor(x => x.CardHolderLastName).NotEmpty().WithMessage("Soyad boş olamaz.");
            RuleFor(x => x.CardNumber).NotEmpty().WithMessage("Kart numarası boş olamaz.");
            RuleFor(x => x.Type).NotEqual((CardType)0).WithMessage("Lütfen geçerli bir kart tipi seçiniz.");
        }
    }
}
