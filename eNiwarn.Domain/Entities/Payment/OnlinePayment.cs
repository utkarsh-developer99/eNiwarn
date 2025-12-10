using eNiwarn.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Payment
{
    public class OnlinePayment : CommonDateByOn
    {
        [Required]
        public long ApplicationCode { get; set; }
        [Required]
        public string MerchantBatchCode { get; set; }
        [Required]
        public Common.EnumComman.PaymentMethodMode PaymentMethodMode { get; set; }
        [Required]
        public int Transactions { get; set; }
        [Required]
        public long InvoiceId { get; set; }
        [Required]
        public decimal TotalAmount { get; set; }
        public decimal PaidAmount { get; set; }

        public Common.EnumComman.ReceiptStatus ReceiptStatus { get; set; }
        public Common.EnumComman.PaymentStatus PaymentStatus { get; set; }
        public string TransactionRefNo { get; set; }
        public string StatusXX { get; set; }
        public Common.EnumComman.FlagYesNo EnableSchedule { get; set; }
        public string FinalStatus { get; set; }
        public string OnlinePaymentXMLSent { get; set; }
        public string OnlinePaymentXMLReceived { get; set; }
        public OnlinePayment()
        {
            ApplicationCode = 0;
            MerchantBatchCode = "";
            PaymentMethodMode = EnumComman.PaymentMethodMode.NotDefined;
            Transactions = 0;
            TotalAmount = 0;
            ReceiptStatus = EnumComman.ReceiptStatus.NotDefined;
            PaymentStatus = EnumComman.PaymentStatus.NotDefined;
            TransactionRefNo = "";
            StatusXX = "";
            EnableSchedule = EnumComman.FlagYesNo.NotDefined;
            FinalStatus = "";
            OnlinePaymentXMLSent = "";
            OnlinePaymentXMLReceived = "";
        }


    }
}
