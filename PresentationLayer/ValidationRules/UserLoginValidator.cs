using BusinessLayer.DTOs;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PresentationLayer.ValidationRules
{
    public class UserLoginValidator : AbstractValidator<UserLoginDto>
    {
        public UserLoginValidator()
        {
            RuleFor(x => x.Input).NotEmpty().WithMessage("Kullanıcı adı veya e-posta boş olamaz.");
            RuleFor(x => x.Password).NotEmpty().WithMessage("Parola boş olamaz.");
        }
    }
}
