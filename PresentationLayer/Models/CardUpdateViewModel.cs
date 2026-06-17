using BusinessLayer.DTOs;

namespace PresentationLayer.Models
{
    public class CardUpdateViewModel
    {
        public CardUpdateDto UpdateDto { get; set; }

        public string IdentityNumber { get; set; }
    }
}
