using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntitiyLayer.Entities
{
    public class Campaign
    {
        [Dapper.Contrib.Extensions.Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal MinDepositAmount { get; set; }
        public decimal RewardPercentage { get; set; }
        public decimal MaxRewardLimit { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
    }
}
