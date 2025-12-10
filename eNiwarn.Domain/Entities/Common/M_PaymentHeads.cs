using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Common
{
    public class M_PaymentHeads
    {
        public int PaymentHeadCode { get; set; }
        public string PaymentHead { get; set; }
        public int NTRPPaymentCode { get; set; }
        public int OrderContent { get; set; }

        
        public bool isActive { get; set; }
        public M_PaymentHeads()
        {
            PaymentHeadCode = 0;
            PaymentHead = "";
            NTRPPaymentCode = 0;
            OrderContent = 0;
            isActive = false; 
        }
    }

    public class M_Schemes
    {
        public int SchemeId { get; set; }
        public string? SchemeName { get; set; }
        public int RebatePercentage { get; set; }
        
    }
}
