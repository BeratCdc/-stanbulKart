using FluentValidation;
using PresentationLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace PresentationLayer.ValidationRules
{
    public class DepositValidator : AbstractValidator<DepositViewModel>
    {
        public DepositValidator()
        {
            // 0'dan küçük para yüklenemez kuralı
            RuleFor(x => x.Amount)
                .GreaterThan(0).WithMessage("Yüklenecek tutar 0 TL'den büyük olmalıdır.")
                .LessThanOrEqualTo(5000).WithMessage("Güvenlik gereği tek seferde maksimum 5.000 TL yüklenebilir.");

            // Kart ID'si boş gelemez kuralı (Opsiyonel ama hayat kurtarır)
            RuleFor(x => x.CreditCardId)
                .GreaterThan(0).WithMessage("Lütfen işlem yapılacak geçerli bir kart seçin.");
            RuleFor(x => x.IstanbulKartId)
                .GreaterThan(0).WithMessage("Lütfen işlem yapılacak geçerli bir kart seçin.");
        }
    }
}
