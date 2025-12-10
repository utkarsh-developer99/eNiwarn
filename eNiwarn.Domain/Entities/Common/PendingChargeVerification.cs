using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Common
{
    public class PendingChargeVerification : CommonDateByOn
    {
        public long ApplicationCode { get; set; }

        public string ApplicationNumber { get; set; }
        public string? PaymentHeadCode { get; set; }
        public decimal? TotalCharge { get; set; }
        public decimal? TotalPaymentCharge { get; set; }
        public decimal? TotalPendingCharge { get; set; }
        public string? EO_Email { get; set; }
        public string? Hod_Email { get; set; }
        public string? EO_UserId { get; set; }
        public string? EO_UserName {  get; set; }
		public string? Hod_UserId { get; set; }          
		public string? Hod_UserName { get; set; }          
        public string? ActionName { get; set; }
        public string? IsSelfComplinesVerified { get; set; }
        public long? InvoiceRefId { get; set; }
        
        //[DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime? EO_CreateDate { get; set; }
        //[DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime? HOD_ApprovedDate { get; set; }

    }



}
