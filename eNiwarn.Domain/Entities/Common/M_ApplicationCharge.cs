using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Common
{
    public class M_ApplicationCharge : CommonDateByOn
    {
        public int Id { get; set; }
        public int ChargeHeadID { get; set; }
        public string ChargeDesc { get; set; }
        public decimal Fees { get; set; }
        public string? SortName { get; set; }
        public bool IsValid { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public bool IsDeleted { get; set; } 
        public int NoOfPenaltyCharged { get; set; }
        public bool IsDefault { get; set; }
        public int isMultiplePenalty { get; set; } 
        public long UserId { get; set; }
    }
}
