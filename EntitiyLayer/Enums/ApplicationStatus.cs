using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntitiyLayer.Enums
{
    public enum ApplicationStatus
    {
        Pending = 1,     // Admin Onayı Bekliyor
        Approved = 2,    // Onaylandı (Kart Basım Aşamasında)
        Rejected = 3,    // Reddedildi
        InTransit = 4,   // Kargoya Verildi (Yolda)
        Delivered = 5    // Teslim edildi
    }
}
