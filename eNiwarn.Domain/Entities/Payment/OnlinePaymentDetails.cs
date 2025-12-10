using eNiwarn.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Payment
{
    public class OnlinePaymentDetails : CommonDateByOn
    {
        [Required]
        public long ApplicationCode { get; set; }
        [Required]
        public string MerchantBatchCode { get; set; }
        //[Required]
        //public string OrderPaymentCode { get; set; }
        [Required]
        public int PaymentTypeCode { get; set; }
        [Required]
        public decimal Amount { get; set; }
        public OnlinePaymentDetails()
        {
            ApplicationCode = 0;
            MerchantBatchCode = string.Empty;
            PaymentTypeCode = 0;
            Amount = 0;
        }
    }
}
