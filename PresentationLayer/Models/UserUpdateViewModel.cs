using BusinessLayer.DTOs;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace PresentationLayer.Models
{
    public class UserUpdateViewModel
    {
        public UserUpdateDto UpdateDto { get; set; } 
        public List<SelectListItem> RoleList { get; set; }
        public List<CardListDto> UserCards { get; set; }

    }
}
