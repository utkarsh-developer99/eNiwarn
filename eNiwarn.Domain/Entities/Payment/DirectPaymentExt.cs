using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Payment
{
    public class DirectPaymentExt:DirectPayment
    {
        public string OfficeName { get; set; } = string.Empty;
        public string ToUserName { get; set; } = string.Empty;
        public string ApplicationNumber { get; set; } = string.Empty;
        public string ActionDesc { get; set; } = string.Empty;

        
        //public string PPUserName { get; set; } = string.Empty;
    }
}
