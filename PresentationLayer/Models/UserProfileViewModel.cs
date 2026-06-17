using System.ComponentModel.DataAnnotations;

namespace PresentationLayer.Models
{
    public class UserProfileViewModel
    {
        [Required(ErrorMessage = "Ad alanı zorunludur.")]
        public string FirstName { get; set; }
        [Required(ErrorMessage = "Soyad alanı zorunludur.")]
        public string LastName { get; set; }
        [Required(ErrorMessage = "Email alanı zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir email adresi giriniz.")]
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string CurrentPassword { get; set; }
        public string NewPassword { get; set; }
        [Compare("NewPassword", ErrorMessage = "Yeni şifreler birbiriyle eşleşmiyor!")]
        public string ConfirmNewPassword { get; set; }
    }
}
