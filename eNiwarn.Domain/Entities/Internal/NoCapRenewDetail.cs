using eNiwarn.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Internal
{
    public class NoCapRenewDetail : CommonDateByOn
    {
        public long NOCAP_ID { get; set; }
        public long ApplicationCode { get; set; }
        public string? ApplicationNumber { get; set; }
        public string? ProjectName { get; set; }
        public string? NOCNumber { get; set; }
        public string? AppTypeDesc { get; set; }
        public string? AppPurposeDesc { get; set; }
        public string? NocapNOCFilePathName { get; set; }
        public string? SelfComplianceFilePathName { get; set; }
        public int NocapNOCFilePathID { get; set; }
        public int SelfComplianceFilePathID { get; set; }
        public char SelfComplianceSubmitted { get; set; }
        public char Rebate { get; set; }
        public DateTime RebateFromDate { get; set; }
        public DateTime RebateToDate { get; set; }
        public decimal TotalChargeAmount { get; set; }
        public decimal TotalPaymentAmount { get; set; }
        public decimal RemainingAmount { get; set; }
        public long InternalUserId { get; set; }
        public DateTime PaymentCalculatedByEODate { get; set; }
        public long InvoiceId { get; set; }
        public int StateCode { get; set; }
        public int ActionId { get; set; }
        public DateTime EO_CreateDate { get; set; }
        public DateTime HOD_ApprovedDate { get; set; }
        public string? EO_Name { get; set; }
        public string? HOD_Name { get; set; }
        public string? DecodeID { get; set; }
        public bool isSubmitted { get; set; }
       

    }
}
