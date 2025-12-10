using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Payment
{
    public class NOCAP_Charge_Details
    {
        public Guid ApplicationHeadWisePaymentID { get; set; }
        public long ApplicationCode { get; set; }
        public int PaymentHeadCode { get; set; }
        public string  PaymentHeadName { get; set; }
        public decimal Amount { get; set; }
        public Guid NOCAP_CVID { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string Remarks { get; set; }
        public decimal PaymentCharge { get; set; }
        public decimal FinalPaidAmount { get; set; }
        public decimal QuantumKLD { get; set; }
        public decimal QuantumKLY { get; set; }
        public decimal AppliedRebate { get; set; }
        public string? Category { get; set; }
        public decimal? GWAbstractionRate { get; set; }
        public string? Period_Days_Years { get; set; }
        public string? GWCharges { get; set; }
        public decimal? FinalGWCharges { get; set; }
    }
}
