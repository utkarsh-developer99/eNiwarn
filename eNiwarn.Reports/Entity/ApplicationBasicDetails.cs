
 
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace eNiwarn.Report.Entity
{
    public class ApplicationBasicDetails
    {
        public string FullPath { get; set; }
        public long ApplicationCode { get; set; }
        public long UserID { get; set; }
        public string EC { get; set; }
        public string WetlandName { get; set; }
        public string OldApplicationNumber { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public string Address { get; set; }

        public string RegionalOfficeAddress { get; set; }
        public string HQOfficeAddress { get; set; }
        public string OfficeName { get; set; }
        public string HQOfficeName { get; set; }
        public string OfficeEmail { get; set; }
        public string HQOfficeEmail { get; set; }
        public int OfficeId { get; set; }
        public int HQOfficeId { get; set; }
        public string OfficeContactNumber { get; set; } 
        public string HQOfficeContactNumber { get; set; }
        public string OfficePinCode { get; set; }
        public string HQOfficePinCode { get; set; }
        public string GuideLine { get; set; }
        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public int Pincode { get; set; }

        public int IsPaymentStatus { get; set; }
        public int AreaTypeCode { get; set; }
        public string AreaTypeDesc { get; set; }
        public int AreaTypeCatCode { get; set; }
        public string AreaTypeCatDesc { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public decimal Latitude { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public decimal Longitude { get; set; }


        public string WhetherIndustryIsMSME { get; set; }
        public int MSMETypeCode { get; set; }
        public string MSMETypeDesc { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public char? isWetLandArea { get; set; }

        public int WetLandCode { get; set; }
        public int GWREYears { get; set; }
        public int NoOfMinePitsExisting { get; set; }
        public int NoOfMinePitsProposed { get; set; }
        public int TotalNoOfMinePits { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public int GWUtilizationPurposeCode { get; set; }

        public string WeatherGWUtilizationDesc { get; set; }
        public string PostalAddress { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public char isExistingNOC { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public string ProjectName { get; set; }

        

        public string PaymentReceiptFilePath { get; set; }

        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime? DateOfCommencementExistingNOC { get; set; }

        public string DateOfCommencementExistingNOCAsString { get { return (DateOfCommencementExistingNOC.ToString() == "01/01/0001 00:00:00") ? "" : DateOfCommencementExistingNOC.ToString(); } }
        public string ApplicationNumber { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public string ExistingNOCNumber { get; set; }

        public string ExistingNOCFilePath { get; set; }
        public string ExistingNOCAttachmentFilePath { get; set; }
        public string NocNumber { get; set; }
        public int isExistingNOCVerified { get; set; }
        public int GWRECategoryCode { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        [Range(typeof(decimal), "0", "9999999", ErrorMessage = "{0} must be a decimal/number between {1} and {2}.")]
        public decimal GreenBeltArea { get; set; }
        [Required(ErrorMessage = "This field is mandatory to check.")]
        public bool? GreenBeltCheck { get; set; }
        [Required(ErrorMessage = "This field is mandatory to check.")]
        public bool? SwimmingPoolCheck { get; set; }
        public string CompanyName { get; set; }
        public string AppPurposeDesc { get; set; }
        public string AppTypeDesc { get; set; }
        public string ApplicationCreateBy { get; set; }
        public int TotalApplicationCount { get; set; }
        public int ApplicationStageID { get; set; }
        public int NoOfExistingGWAbstractionStructures { get; set; }
        public int NoOfProposedGWAbstractionStructures { get; set; }
        public int TotalNoOfGWAbstractionStructures { get; set; }
        public decimal ExistingApplicationCharge { get; set; }
        public decimal Applied_QuantumKLD { get; set; }
        public decimal Applied_QuantumKLY { get; set; }

        public decimal QuantumKLD { get; set; }
        public decimal QuantumKLY { get; set; }
        public decimal QuantumKLD_abstraction { get; set; }
        public decimal QuantumKLY_abstraction { get; set; }
        public decimal QuantumKLD_dewatering { get; set; }
        public decimal QuantumKLY_dewatering { get; set; }
        public decimal QuantumKLD_Total { get; set; }
        public decimal QuantumKLY_Total { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal AmountPaid { get; set; }
        public decimal AmountPending { get; set; }
        public string AmountPendingInWord { get; set; }
        public bool DrinkingDomesticUse { get; set; }
        public bool ConstructionUse { get; set; }
        public bool CommercialUse { get; set; }
        public bool DewateringUse { get; set; }
        public byte Submitted { get; set; }
        public DateTime? SubmittedDate { get; set; }
        public DateTime? NOC_ValidUpto { get; set; }
        public int CompanyNameCode { get; set; }
        public int QuantumCode { get; set; }
        public string QuantumName { get; set; }
        public int ApplicationTypeCatCode { get; set; }
        public string AppTypeCatDesc { get; set; }
        public int AppSubTypeCode { get; set; }
        public string AppSubTypeName { get; set; }
        public string ApplicationStatus { get; set; }
        public string ApplicationStage { get; set; }
        public string ApplicationRemarks { get; set; }
        public int ActionId { get; set; }
        public string InternalTOUserName { get; set; }
        public string InternalUserId { get; set; }
        public string InternalFromUserName { get; set; }
        public string StageName { get; set; }
        public string PPUserName { get; set; }
        public string PPUserEmail { get; set; }
        public string PPUserMobile { get; set; }
        public int ActionStageId { get; set; }
        public DateTime ActionDate { get; set; }
        public DateTime? NOCDateOfIssuance { get; set; }
        public DateTime? SubmittedDate_NOCValidFrom { get; set; }
        public Int32 AppMovementHistoryID { get; set; }
        public Int64 InvoiceId { get; set; }
        public bool IsEAC { get; set; }
        public bool IsEACByPass { get; set; }
        public int EAC_Action { get; set; }
        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public int Geology_PP { get; set; }
        public string ExemptionRemarks { get; set; }
        public string ExemptionStatus { get; set; }
        public long UploadFileId { get; set; }
        public int ApplicationTypeCode { get; set; }
        public int ApplicationPurposeCode { get; set; }
        public Int64 InternalToUserID { get; set; }
        public Int64? InternalFromUserId { get; set; }
        public string NocFilePath { get; set; }
        public string FilePath { get; set; }
        public string RR_FilePath { get; set; }
        public string RR_EAC_FilePath { get; set; }
        public int WaterQualityTypeCode { get; set; }
        public string WaterQualityDesc { get; set; }
        public int StateCode { get; set; }
        public string StateName { get; set; }
        public int DistrictCode { get; set; }
        public string DistrictName { get; set; }
        public int BlockCode { get; set; }
        public string BlockName { get; set; }
        public string GeologyName_PP { get; set; }
        public string EAC_Type { get; set; }
        public string EAC_Status { get; set; }
        public string NOC_Condition { get; set; }
        public string NOC_Condition1 { get; set; }
        public string NOC_Condition2 { get; set; }
        public string NOC_Condition3 { get; set; }
        public string NOC_Condition4 { get; set; }
        public string NOC_Condition5 { get; set; }
        public string QRCodeURL { get; set; }
        public bool IsExemption { get; set; }
        public long? RefAppCode { get; set; }
        public long? RenewalAppCode { get; set; }
        public bool? IsInspectionDone { get; set; }
        public bool NonCompliancePenalty { get; set; }
        public DateTime? InspectionDate { get; set; }
        public decimal? Previous_Noc_Quantum_KLD { get; set; }
        public decimal? Previous_Noc_Quantum_KLY { get; set; }
        [Required]
        public int? RenewalQuantumConditionId { get; set; }
        public string RenewalQuantumCondition { get; set; }
        [Required]
        public decimal? RenewalQuantum_KLD { get; set; }
        [Required]
        public decimal? RenewalQuantum_KLY { get; set; }
        public bool CGWA_NOC { get; set; }
        public bool? OtherCGWA_NOC { get; set; }
        public string IsImposePenality { get; set; }
        public string JsonDataForPenalty { get; set; }
        public string JsonDataForIlligalQuantum { get; set; }
        public string IsImposeEW { get; set; }
        public int SchemeId { get; set; }
        public string SchemeName { get; set; }
        public int? RenewalSerialNo { get; set; }
        public bool? IsAvailRebate { get; set; }
        public int NocapFinalTotalStructure { get; set; }
        public decimal? FinalTotalKLD_Abstraction { get; set; }
        public decimal? FinalTotalKLD_Dewatering { get; set; }
        public decimal? FinalTotalKLY_Abstraction { get; set; }
        public decimal? FinalTotalKLY_Dewatering { get; set; }
        public int? FinalTotalNumberOfPZ { get; set; }
        public int? FinalTotalNumberOfDWLR { get; set; }
        public bool? IsNocapQuantumVerified { get; set; }
        public string IsRebateByEOVerified { get; set; }
       
        public string IsRebateByEOVerifiedNextRenewal { get; set; }
        public DateTime? OtherCGWAFromDate { get; set; }
        [Required]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime? OtherCGWAToDate { get; set; }
        [Required]
        public decimal? OtherCGWATotalAmount { get; set; }
        [Required]
        [FileExtensions(Extensions = "pdf", ErrorMessage = "Please select only pdf file")]

        public decimal? OtherCGWATotalAmount_EO { get; set; }
       
        public string GWREYearDesc { get; set; }


        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public int? DoubleTaxationStatus { get; set; }

        public int ApplicationStatus1 { get; set; }
        public string SaveType { get; set; }
        public DateTime? InvoiceDate { get; set; }
        public string NocapApplicationNumber { get; set; }
        public decimal PP_Applied_QuantumKLD { get; set; }
        public decimal PP_Applied_QuantumKLY { get; set; }
        public int Comman_ActionId { get; set; }
        /// Other Add 
        public int ChargeDetailRefNo { get; set; }
        public DateTime? ChargeDetailRefDate { get; set; }
        public string RefNocNumber { get; set; }
        public DateTime? NocapFromDate { get; set; }
        public DateTime? NocapToDateDate { get; set; }
        public int? ReceiptSrNo { get; set; }
        public string PanNumber { get; set; }
        public string GSITNumber { get; set; }
        public int? WorkflowID { get; set; }
        public int? WFStageSNo { get; set; }
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime? DoubleTaxationEOFromDate { get; set; }
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime? DoubleTaxationEOToDate { get; set; }
        public List<eNiwarn.Report.Entity.ChargeCalculation> chargeCalculations { get; set; }
        public List<eNiwarn.Report.Entity.PFMS_HeadWiseFinalPayment> pFMS_HeadWiseFinalPayment { get; set; }
          public List<eNiwarn.Report.Entity.EAC_Condition_Remarks> list_EAC_Condition_Remarks { get; set; }
        public List<eNiwarn.Report.Entity.ApplicationExistingGWStructure> applicationExistingGWStructure { get; set; }
        public List<eNiwarn.Report.Entity.ApplicationProposedGWStructure> applicationProposedGWStructure { get; set; }
        public List<eNiwarn.Report.Entity.Comman_HeaderDetail> comman_HeaderDetail { get; set; }
        
        public ApplicationBasicDetails()
        {
            chargeCalculations = new List<eNiwarn.Report.Entity.ChargeCalculation>();
            pFMS_HeadWiseFinalPayment = new List<eNiwarn.Report.Entity.PFMS_HeadWiseFinalPayment>();
             list_EAC_Condition_Remarks = new List<eNiwarn.Report.Entity.EAC_Condition_Remarks>();
            applicationExistingGWStructure = new List<eNiwarn.Report.Entity.ApplicationExistingGWStructure>();
            applicationProposedGWStructure = new List<eNiwarn.Report.Entity.ApplicationProposedGWStructure>();
            comman_HeaderDetail = new List<eNiwarn.Report.Entity.Comman_HeaderDetail>();
        }

    }

}
