using BusinessLayer.DTOs;

namespace PresentationLayer.Models
{
    public class AccountViewModel
    {
        public UserLoginDto LoginDto { get; set; }
        public UserRegisterDto RegisterDto { get; set; }
    }
}
