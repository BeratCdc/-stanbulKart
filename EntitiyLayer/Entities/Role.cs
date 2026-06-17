using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper.Contrib.Extensions;

namespace EntitiyLayer.Entities
{
    [Dapper.Contrib.Extensions.Table("Roles")]
    public class Role
    {
        [Dapper.Contrib.Extensions.Key]
        public int Id { get; set; }
        public string RoleName { get; set; }
    }
}
