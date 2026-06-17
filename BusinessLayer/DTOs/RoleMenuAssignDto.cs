using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.DTOs
{
    public class RoleMenuAssignDto
    {
        public int MenuId { get; set; }
        public string MenuTitle { get; set; }
        public string Area { get; set; }
        public bool IsAssigned { get; set; }
    }
}
