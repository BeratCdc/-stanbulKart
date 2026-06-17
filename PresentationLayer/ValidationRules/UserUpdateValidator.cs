using BusinessLayer.DTOs;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PresentationLayer.ValidationRules
{
    public class UserUpdateValidator : AbstractValidator<UserUpdateDto>
    {
        public UserUpdateValidator()
        {
            RuleFor(x => x.FirstName).NotEmpty().WithMessage("Ad alanı boş geçilemez.");
            RuleFor(x => x.LastName).NotEmpty().WithMessage("Soyad alanı boş geçilemez.");
            // Email kontrolü
            RuleFor(x => x.Email).NotEmpty().WithMessage("E-posta adresi zorunludur.");
            RuleFor(x => x.Email).EmailAddress().WithMessage("Lütfen geçerli bir e-posta adresi girin.");

            RuleFor(x => x.IdentityNumber).NotEmpty().WithMessage("TC Kimlik Numarası boş geçilemez.");
            RuleFor(x => x.IdentityNumber).Length(11).WithMessage("TC Kimlik Numarası 11 karakter olmalıdır.");
        }
    }
}
