using eNiwarn.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Internal
{
    public class InternalPaymentHead
    {
        public Guid? ApplicationInvoicePendingChargeDetailId { get; set; }
        public long ApplicationCode { get; set; }

        public long? InvoiceId { get; set; }
        public int? PaymentHeadCode { get; set; }
        public decimal Amount { get; set; }
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime? FromDate { get; set; }
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime? ToDate { get; set; }
        public string? Remarks { get; set; }
       
        public string? PaymentHead { get; set; }
        public bool? IsPaymentComplete { get; set; }
        public bool? IsActive { get; set; }
        public string? JsonData { get; set; }
        public decimal? TotalCharge { get; set; }
        public decimal? TotalPaymentCharge { get; set; }
        public decimal? TotalPendingCharge { get; set; }
        public int? NoOfPenaltyCharged { get; set; }
        public string? isSelfComplinesVerified { get; set; }
        public decimal? QuantumKLD { get; set; }
        public decimal? QuantumKLY { get; set; }
        public decimal? PaymentCharge { get; set; }
        public decimal? AppliedRebate { get; set; }
        public bool? isSubmitted { get; set; }
        public bool? WaterQualityCode { get; set; }

    }
}
