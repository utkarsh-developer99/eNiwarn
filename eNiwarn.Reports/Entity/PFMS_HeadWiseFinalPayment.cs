using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Report.Entity
{
	public class PFMS_HeadWiseFinalPayment
	{
        public  Guid PFMSHeadWiseFinalPaymentId { get; set; }
        public  int PFMS_PaymentHead { get; set; }
        public  string PaymentHeadDetail { get; set; }
        public  decimal TotalAmount { get; set; }
        public  decimal AdjustAmount { get; set; }
        public  long AdjRefInvoiceNo { get; set; }
        public decimal BalanceAmount { get; set; }
        public decimal FinalPaidAmount { get; set; }
        public string FinalPaidAmountInWord { get; set; }
        public Guid InvoiceReceiptDetailId { get; set; }
        public long CreateBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public PFMS_HeadWiseFinalPayment() { 
        
        }
    }
}
