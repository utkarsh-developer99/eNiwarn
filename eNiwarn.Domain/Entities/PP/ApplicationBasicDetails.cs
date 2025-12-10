using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.Common.EAC;
using eNiwarn.Domain.Entities.Common.SelfCompliance;
using eNiwarn.Domain.Entities.Company;
using eNiwarn.Domain.Entities.Internal;
using eNiwarn.Domain.Entities.Internal.EAC;
using eNiwarn.Domain.Entities.Internal.EvaluationProcess;
using eNiwarn.Domain.Entities.PP.SelfCompliance;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace eNiwarn.Domain.Entities.PP
{
    public class ApplicationBasicDetails : CommonDateByOn
    {
        public string? FullPath { get; set; }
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
        [Range(typeof(decimal), "0", "999999999", ErrorMessage = "{0} must be a decimal/number between {1} and {2}.")]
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
        public bool DrinkingDomesticUse { get; set; }
        public bool ConstructionUse { get; set; }
        public bool CommercialUse { get; set; }
        public bool DewateringUse { get; set; }
        public byte Submitted { get; set; }
        public DateTime? SubmittedDate { get; set; }
        public DateTime? NOC_ValidUpto { get; set; }
        public DateTime? NOC_ValidUpto_ForUpdate { get; set; }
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
        public Guid ID_MerchantBatchCode { get; set; }


        public string StageName { get; set; }/// <summary>
                                             /// 
                                             /// </summary>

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
        public int? EAC_Action { get; set; }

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
        public string? RefNOCNumber { get; set; }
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
        public decimal AmountPaid { get; set; }
        public decimal AmountPending { get; set; }
        public string AmountPendingInWord { get; set; }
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
        public int Geology_EO { get; set; }
        public bool? PenaltiesWaveOffRequest_EO { get; set; }
        public string? ReasonForPenaltiesWaveOffRequest_EO { get; set; }
        public int? IntegratedTypeId { get;set; }
        public string? IntegratedTypeName { get; set; }
        [Required]
        public string? OtherCGWADepartmentName { get; set; }
        [Required]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime? OtherCGWAFromDate { get; set; }
        [Required]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime? OtherCGWAToDate { get; set; }
        [Required]
        public decimal? OtherCGWATotalAmount { get; set; }
        [Required]
        [FileExtensions(Extensions = "pdf", ErrorMessage = "Please select only pdf file")]
        public IFormFile OtherCGWAFileName { get; set; }
        public string? OtherCGWAFilePath { get; set; }
        public string? OtherCGWAAttachmentFilePath { get; set; }
        public decimal? OtherCGWATotalAmount_EO { get; set; }

        public string GWREYearDesc { get; set; }


        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public int? DoubleTaxationStatus { get; set; }
        public string? DoubleTaxationDescription { get; set; }
        public int ApplicationStatus1 { get; set; }
        public string SaveType { get; set; }
        public string? RejectMovement { get; set; }
        //Use For Report Start
        public int ChargeDetailRefNo { get; set; }
        public DateTime? ChargeDetailRefDate { get; set; }
//        public string RefNocNumber { get; set; }
        public DateTime? NocapFromDate { get; set; }
        public DateTime? NocapToDateDate { get; set; }
        //Use For Report End
        public DateTime? InvoiceDate { get; set; }
        public IFormFile FileName { get; set; }
        public string NocapApplicationNumber { get; set; }
        public decimal? SwimmingPool_QuantumKLD { get; set; }
        public decimal? SwimmingPool_QuantumKLY { get; set; }

        public WaterQuality waterQualityType { get; set; }
        public States states { get; set; }
        public Districts districts { get; set; }
        public SubDistrictBlocks subDistrictBlocks { get; set; }
        public Quantum quantum { get; set; }

        public decimal PP_Applied_QuantumKLD { get; set; }
        public decimal PP_Applied_QuantumKLY { get; set; }
        public int Comman_ActionId { get; set; }
         public int? IsReviveProcessing { get; set; }
        public int? IsRevivedApplication { get; set; }
        public long? RevivalRefAppCode { get; set; }
        public long? RevivalOrignalAppCode { get; set; }
        public bool? IsNocapDataOnRevival { get; set; } 
        public string? RevivalRefApplicationNumber { get; set; }
        public int? RevivalRefApplicationPurposeCode { get; set; }
        public bool? IsEACQuantumChange { get; set; }
        public bool? IsEOQuantumChange { get; set; }
        [Required]
        public bool? IsRevivalFeeApplicable { get; set; }
        [Required]
        public string? RevivalWaiveOffRemarks { get; set; } 
        public IFormFile? RevivalWaiveOffFilePdf { get; set; }
        public string? RevivalWaiveOffFilePath { get; set; }
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
		public DateTime? DateOfRejection { get; set; }
		[DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
		public DateTime? Rev_NOCValidFrom { get; set; }
		[DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
		public DateTime? Rev_NOCValidTo { get; set; }
        public int WFStageID { get; set; }
        public bool IsExtendedNOC { get; set; }
        public string? RevivalStatus { get; set; }
        public PreviousApplicationDetails previousApplicationDetails { get; set; }
        public ApplicationTypeCategory applicationTypeCategory { get; set; }
        public CompanyProfile? companyProfile { get; set; }
        public ApplicationPurpose? applicationPurpose { get; set; }
        public ApplicationSubType? applicationSubType { get; set; }
        public EAC_Types EAC_Types { get; set; }
        public EAC_Details EAC_Details { get; set; }
        public EAC_Schedule EAC_Schedule { get; set; }
        public Holidays Holidays { get; set; }
        public EAC_ActionHistory EAC_ActionHistory { get; set; }
        public List<EAC_ActionHistory> EAC_ActionHistory_List { get; set; }
        public ApplicationProposedGWStructure applicationProposedGWStructure { get; set; }
        public ApplicationExistingGWStructure applicationExistingGWStructure { get; set; }
        public List<ApplicationInvoiceDetail> applicationInvoiceDetail { get; set; }
        public List<ChargeCalculation> chargeCalculations { get; set; }
        public List<PFMS_HeadWiseFinalPayment> pFMS_HeadWiseFinalPayment { get; set; }
        public ApplicationInvoiceMaster applicationInvoiceMaster { get; set; }
        public UserNswsM objUserNswsM { get; set; }
        public ConstructionCompletionM constructionCompletionM { get; set; }
        [Required]
        [FileExtensions(Extensions = "pdf", ErrorMessage = "Please select only pdf file")]
        public IFormFile COMPLETIONCERTIFICATE_FileName { get; set; }
        [FileExtensions(Extensions = "pdf", ErrorMessage = "Please select only pdf file")]
        public IFormFile NocFileName { get; set; }
        public Attachments oldNocattachment { get; set; }
        public NBCDataDetail nbcDataDetail { get; set; }
        public NonNBCDataDetail nonNBCDataDetail { get; set; }
        public ApplicationMovementHistory applicationMovementHistory { get; set; }
        public List<EO_AttachmentRemarks> EOAttachment { get; set; }
        public List<RaiseQuerySelfInspection> RaiseQuerySelfInspection { get; set; }
        public List<InternalPaymentHead> InternalPaymentHeads { get; set; }
        public List<Attachments> Attachment { get; set; }

        public EvaluationStageDetail evaluationStageDetail { get; set; }
        public M_EvaluationStageValidate m_EvaluationStageValidate { get; set; }
        public IN_EvaluationOfficerActionDetails iN_EvaluationOfficerActionDetails { get; set; }
        public List<IN_EvaluationOfficerActionDetails> iN_EvaluationOfficerActionDetailsS { get; set; }
        public List<ApplicationExistingGWStructure> applicationExistingGWStructures { get; set; }
        public List<ApplicationWaterRequirement> applicationWaterRequirements { get; set; }
        public ApplicationType applicationType { get; set; }
        public Office offices { get; set; }
        public List<ApplicationProposedGWStructure> applicationProposedGWStructures { get; set; }
        public List<EAC_Schedule> eAC_Schedules { get; set; }
        public List<NBCDataDetail> nBCDataDetails { get; set; }
        public List<NonNBCDataDetail> nonNBCDataDetails { get; set; }
        public List<ApplicationDewateringExistingStructure> dewateringExistingStructures { get; set; }
        public List<ApplicationDewateringProposedStructure> dewateringProposedStructures { get; set; }
        public ApplicationDewateringExistingDetails dewateringExistingDetails { get; set; }
        public Comman_HeaderDetail comman_HeaderDetail { get; set; }
        //public M_GWREYear m_GWREYear { get; set; }
        public List<string> StringList { get; set; }
        public List<EAC_Condition_Remarks> list_EAC_Condition_Remarks { get; set; }
        public List<ExcessQuantumWDByAppCode> ExcessQuantumWDByAppCodes { get; set; }
        public RecommendedQuantumKLD RecommendedQuantumKLDs { get; set; }
        public ApplicationAgricultureActivities applicationAgricultureActivities { get; set; }
        public ApplicationIndivisualHouseHold applicationIndivisualHouseHold { get; set; }
        public int? ReceiptSrNo { get; set; }
        public string? PanNumber { get; set; }
        public string? GSITNumber { get; set; }
        public int? WorkflowID { get; set; }
        public int? WFStageSNo { get; set; }
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime? DoubleTaxationEOFromDate { get; set; }
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime? DoubleTaxationEOToDate { get; set; }
        public Domain.Entities.Internal.EOVerifiedStructures eoVerifiedStructures { get; set; }
		public bool? IsRaisedQuery { get; set; }

        public string? ChargeRevisionStatus { get; set; }
        public GWRequirement gwrequirement { get; set; }

        public ApplicationBasicDetails()
        {
            nbcDataDetail = new NBCDataDetail();
            nonNBCDataDetail = new NonNBCDataDetail();
            companyProfile = new CompanyProfile();
            applicationMovementHistory = new ApplicationMovementHistory();
            applicationPurpose = new ApplicationPurpose();
            quantum = new Quantum();
            applicationType = new ApplicationType();
            applicationSubType = new ApplicationSubType();
            applicationTypeCategory = new ApplicationTypeCategory();
            waterQualityType = new WaterQuality();
            states = new States();
            districts = new Districts();
            subDistrictBlocks = new SubDistrictBlocks();
            evaluationStageDetail = new EvaluationStageDetail();
            m_EvaluationStageValidate = new M_EvaluationStageValidate();
            oldNocattachment = new Attachments();

            EOAttachment = new List<EO_AttachmentRemarks>();
            Attachment = new List<Attachments>();
            iN_EvaluationOfficerActionDetails = new IN_EvaluationOfficerActionDetails();
            iN_EvaluationOfficerActionDetailsS = new List<IN_EvaluationOfficerActionDetails>();
            EAC_Types = new EAC_Types();
            EAC_Details = new EAC_Details();
            EAC_Schedule = new EAC_Schedule();
            eAC_Schedules = new List<EAC_Schedule>();
            Holidays = new Holidays();
            EAC_ActionHistory = new EAC_ActionHistory();
            applicationProposedGWStructure = new ApplicationProposedGWStructure();
            applicationExistingGWStructure = new ApplicationExistingGWStructure();
            objUserNswsM = new UserNswsM();
            applicationInvoiceDetail = new List<ApplicationInvoiceDetail>();
            applicationExistingGWStructures = new List<ApplicationExistingGWStructure>();
            applicationWaterRequirements = new List<ApplicationWaterRequirement>();
            chargeCalculations = new List<ChargeCalculation>();
            applicationInvoiceMaster = new ApplicationInvoiceMaster();
            pFMS_HeadWiseFinalPayment = new List<PFMS_HeadWiseFinalPayment>();
            offices = new Office();
            constructionCompletionM = new ConstructionCompletionM();
            applicationProposedGWStructures = new List<ApplicationProposedGWStructure>();
            nBCDataDetails = new List<NBCDataDetail>();
            nonNBCDataDetails = new List<NonNBCDataDetail>();
            dewateringExistingStructures = new List<ApplicationDewateringExistingStructure>();
            dewateringProposedStructures = new List<ApplicationDewateringProposedStructure>();
            dewateringExistingDetails = new ApplicationDewateringExistingDetails();
            comman_HeaderDetail = new Comman_HeaderDetail();
            //m_GWREYear = new M_GWREYear();
            EAC_ActionHistory_List = new List<EAC_ActionHistory>();
            StringList = new List<string>();
            list_EAC_Condition_Remarks = new List<EAC_Condition_Remarks>();
            RaiseQuerySelfInspection = new List<RaiseQuerySelfInspection>();
            InternalPaymentHeads = new List<InternalPaymentHead>();
            ExcessQuantumWDByAppCodes = new List<ExcessQuantumWDByAppCode>();
            RecommendedQuantumKLDs = new RecommendedQuantumKLD();
            previousApplicationDetails = new PreviousApplicationDetails();
            applicationAgricultureActivities = new ApplicationAgricultureActivities();
            applicationIndivisualHouseHold = new ApplicationIndivisualHouseHold();
            eoVerifiedStructures = new EOVerifiedStructures();
            gwrequirement = new GWRequirement();

        }

        public int ID
        {
            get;
            set;
        }
        public string Name
        {
            get;
            set;
        }
        public IEnumerable<SelectListItem> Skills
        {
            get;
            set;
        }


        //public ICollection<ApplicationBasicDetails> cApplicationBasicDetails { get; set; } = new HashSet<ApplicationBasicDetails>();
    }

}
