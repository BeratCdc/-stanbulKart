using BusinessLayer.DTOs;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PresentationLayer.ValidationRules
{
    public class UserRegisterValidator : AbstractValidator<UserRegisterDto>
    {
        public UserRegisterValidator()
        {
            RuleFor(x => x.FirstName).NotEmpty().WithMessage("Ad alanı boş geçilemez.");

            // Email kontrolü
            RuleFor(x => x.Email).NotEmpty().WithMessage("E-posta adresi zorunludur.");
            RuleFor(x => x.Email).EmailAddress().WithMessage("Lütfen geçerli bir e-posta adresi girin.");

            // Şifre kuralları
            RuleFor(x => x.Password).NotEmpty().WithMessage("Şifre boş bırakılamaz.");
            RuleFor(x => x.Password).MinimumLength(6).WithMessage("Şifre en az 6 karakter olmalıdır.");

            // Şifre eşleşme kontrolü
            RuleFor(x => x.Password).Equal(x => x.CPassword).WithMessage("Şifreler birbiriyle eşleşmiyor.");

            RuleFor(x => x.IdentityNumber).NotEmpty().WithMessage("TC Kimlik Numarası boş geçilemez.");
            RuleFor(x => x.IdentityNumber).Length(11).WithMessage("TC Kimlik Numarası 11 karakter olmalıdır.");
        }
    }
}
