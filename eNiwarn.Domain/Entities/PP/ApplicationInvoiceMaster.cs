using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.PP
{
    public class ApplicationInvoiceMaster
    {
        public long InvoiceId { get; set; }
        public long ApplicationCode { get; set; }
        public string ApplicationNumber { get; set; }

        public decimal ApplicationProcessingFee { get; set; }
        public decimal GroundWaterAbstractionCharges { get; set; }
        public decimal EnvironmentalCompensationCharges { get; set; }
        public decimal Arrear { get; set; }
        public decimal Penalty { get; set; }
        public decimal TotalApplicationCharge { get; set; }


        public string SystemIP { get; set; }
        public bool isActive { get; set; }
        public bool IsDeleted { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public long ModifiedBy { get; set; }
        public DateTime ModifiedOn { get; set; }
        public string InvoiceTimeStamp { get; set; }
        public string ErrorMessage { get; set; }
        public int OutputID { get; set; }
        public bool IsFinalPaymentSubmit { get; set; }
        public bool IsPaymentDone { get; set; }
        public string Query { get; set; }

        public ApplicationChargeCalculation applicationChargeCalculation { get; set; }
        public List<PartialPayment> PartialPayments { get; set; }
        public ApplicationInvoiceMaster()
        {
            applicationChargeCalculation = new ApplicationChargeCalculation();
            PartialPayments = new List<PartialPayment>();
        }
    }
    public class PartialPayment
    {
        public bool IsPaymentComplete { get; set; }
        public string PaymentHeadCode { get; set; }
        public decimal Amount { get; set; }

    }
}
