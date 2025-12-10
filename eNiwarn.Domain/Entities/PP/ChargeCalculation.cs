using eNiwarn.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.PP
{
    public class ChargeCalculation : CommonDateByOn
    {
        public long ApplicationCode { get; set; }
        public int AppPurposeCode { get; set; }
        public int AppTypeCode { get; set; }
        public int ApplicationSubType { get; set; }
        public int GWUtilizationPurposeCode { get; set; }
        public decimal QuantamKLD { get; set; }
        public decimal QuantamKLY { get; set; }
        public Char isMSME { get; set; }
        public int MSMETypeCode { get; set; }
        public int StateCode { get; set; }
        public int DistrictCode { get; set; }
        public int SubDistrict { get; set; }
        public bool ConstructionUse { get; set; }
        public bool DewateringUse { get; set; }
        public bool drinkingDomesticUse { get; set; }
        public Nullable<DateTime> DateofCommencement { get; set; }
        // public DateTime DateofSubmission { get; set; }
        public bool WhetherGroundwaterConstruction { get; set; }
        public bool NOCTaken { get; set; }
        public Nullable<decimal> ConstructionQuantum { get; set; }
        public Nullable<DateTime> StartDateConstruction { get; set; }
        public Nullable<DateTime> DateOfCompletion { get; set; }
        public int WaterQualityTypeCode { get; set; }
        public Int64? InvoiceDetailsId { get; set; }
        public Int64 InvoiceId { get; set; }
        public string C1 { get; set; }
        public string C2 { get; set; }
        public string C3 { get; set; }
        public string C4 { get; set; }
        public string C5 { get; set; }
        public string C6 { get; set; }
        public string C7 { get; set; }
        public string C8 { get; set; }
        public string C9 { get; set; }
        public string C10 { get; set; }
        public string C11 { get; set; }
        public string C12 { get; set; }
        public string C13 { get; set; }
        public bool IsPaymentComplete { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal Amount { get; set; }
        public string PaymentHeadId { get; set; }
        public string PaymentHead { get; set; }
        public decimal ExistingQuantumKld { get; set; }
        public decimal ProposedQuantumKld { get; set; }
        public decimal TotalQuantumKld { get; set; }
        public decimal ExistingQuantumKly { get; set; }
        public decimal ProposedQuantumKly { get; set; }
        public decimal TotalQuantumKly { get; set; }
        public string JsonData { get; set; }
        public DateTime TransactionDate { get; set; }
        public DateTime? DateOfSubmissionSelfInspection { get; set; }
        public DateTime? DateOfSubmission { get; set; }
        public DateTime? NOCAPPendingChargeApprovalDate { get; set; }
        public bool? IsUseTestParameter { get; set; }
        public string ReceiptSrNo { get; set; }
         

    }
    public class ApplicationInvoiceAdjustAmount
    {
        public string PaymentHead { get; set; }
        public string TotalPaymentCharge { get; set; }
    }
}
