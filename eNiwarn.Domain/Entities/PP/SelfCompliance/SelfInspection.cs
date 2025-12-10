using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.PP.SelfCompliance
{
    public class SelfInspection
    {
        public Guid SelfInspectionID { get; set; }
        public Guid SelfComplianceID { get; set; }
        public long AppCode { get; set; }
        public bool VerifyData { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime DateOfInspection { get; set; }

        [Range(0, 9999999999999999.99, ErrorMessage = "Please enter valid Number")]
        public decimal DailyGWAbstrationQuantum { get; set; }

        [Range(0, 9999999999999999.99, ErrorMessage = "Please enter valid Number")]
        public decimal DailyGWDewateringQuantum { get; set; }

        public decimal DailyGWQuantumTotal { get; set; }

        [Range(0, 9999999999999999.99, ErrorMessage = "Please enter valid Number")]
        public decimal AnnualGWAbstrationQuantum { get; set; }

        [Range(0, 9999999999999999.99, ErrorMessage = "Please enter valid Number")]
        public decimal AnnualGWDewateringQuantum { get; set; }

        public decimal AnnualGWQuantumTotal { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please enter valid integer Number")]
        public int InspNoOfStructures { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public int WFMOutletTypeCode { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public string WFMInstalled_String { get; set; }

        public bool WFMInstalled { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public int WFMInstalledNos { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public int CommonOutletValue { get; set; }

        public bool isActive { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public int? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public string? PZ_isConstructed_String { get; set; }
        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public int? PZ_isConstructed { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please enter valid integer Number")]
        public int? PZ_NoOfStructures { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public string? PZ_Remarks { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public string? AddlKeyWells_isConstructed_String { get; set; }

        public bool? AddlKeyWells_isConstructed { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public int? AddlKeyWell_NoOfStructures { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public string? AddlKeyWells_Remarks { get; set; }

        public string PZDetails { get; set; }
        public string KWDetails { get; set; }
        public Guid SelfCompliancePart2ID { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public string? WaterQuality { get; set; }

        public bool? WQIsOk { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public string WaterQualityType { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        [Range(1, int.MaxValue, ErrorMessage = "Please enter valid integer Number")]
        public int? WQNoOfSample { get; set; }

        public IFormFile WQAttacmentFile { get; set; }
        public string? WQAttacmentFilePath { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public string? WQRemarks { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public string? WQAnalysedByGovString_Mine { get; set; }

        public bool? WQAnalysedByGov_Mine { get; set; }
        public int? NoOfSample_Mine { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public IFormFile AttacmentFile_Mine { get; set; }

        public string? AttacmentFile_Mine_Path { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public string? Remarks_Mine { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public string? FLMeter_isCalibrated_Insp { get; set; }

        public bool? FLMeter_isCalibrated { get; set; }

        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime? FLMeter_CalibrationDate { get; set; }

        public IFormFile FLMeter_CalibrationCertFile { get; set; }
        public string? FLMeter_CalibrationCertFilePath { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public string? FLMeter_Remarks { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public string? ARRWH_isImplemented_Insp { get; set; }

        public bool? ARRWH_isImplemented { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public IFormFile ARRWH_ReportFilePath_Insp { get; set; }

        public string? ARRWH_ReportFilePath { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public IFormFile ARRWH_PhotoFilePath_Insp { get; set; }

        public string? ARRWH_PhotoFilePath { get; set; }
        public decimal? ARRWH_PhotoFile_Latitude { get; set; }
        public decimal? ARRWH_PhotoFile_Longitude { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public string? ARRWH_Remarks { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public string? STP_isInstalled_Insp { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public bool? STP_isInstalled { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public IFormFile STP_PhotoFilePath_Insp { get; set; }

        public string? STP_PhotoFilePath { get; set; }
        public decimal? STP_PhotoFile_Latitude { get; set; }
        public decimal? STP_PhotoFile_Longitude { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public string? STP_Remarks { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public string? ETP_isInstalled_Insp { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public bool? ETP_isInstalled { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public IFormFile ETP_PhotoFilePath_Insp { get; set; }

        public string? ETP_PhotoFilePath { get; set; }
        public decimal? ETP_Photo_Latitude { get; set; }
        public decimal? ETP_Photo_Longitude { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public string? ETP_Remarks { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public string? WARIsSubmitted { get; set; } = "Y";

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public bool? WAuditReportIsSubmitted { get; set; } = true;

        public string? WAuditAttachmentFileData { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public IFormFile AttachmentFile { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please enter valid integer Number")]
        public decimal? WaterAudit_ReductionPercentage { get; set; }

        public decimal? WaterAudit_KLD { get; set; }
        public decimal? WaterAudit_KLY { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public string? WaterAudit_Remarks { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public string? TreatedWaterUse { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public bool? TreatedWaterIsUsed { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public bool IsCheckboxChecked { get; set; }

        public string? OtherAttachmentFileData { get; set; }
        public IFormFile? OtherAttachmentFile { get; set; }
        public string? OtherRemarks { get; set; }
        public bool? IsAvailRebate { get; set; }
        public Guid? RaiseQuerySelfInspectionId { get; set; }
        public int? StateCode { get; set; }

        [Required(ErrorMessage = "Please enter Raise Query Respone.")]
        public string? RaiseQueryResponse { get; set; }
        public string? AreaTypeCatDesc { get; set; }
        public string? ExcessQuantuamJson { get; set; }
        public int? Existing_DWCount { get; set; }
        public int? Existing_DCBCount { get; set; }
        public int? Existing_BWCount { get; set; }
        public int? Existing_TWCount { get; set; }
        public int? Existing_MPuCount { get; set; }
        public int? Existing_MPCount { get; set; }
        public int? Proposed_DWCount { get; set; }
        public int? Proposed_DCBCount { get; set; }
        public int? Proposed_BWCount { get; set; }
        public int? Proposed_TWCount { get; set; }
        public int? Proposed_MPuCount { get; set; }
        public int? Proposed_MPCount { get; set; }
        public int? NumberOfPZ { get; set; }
        public int? NumberOfDWLR { get; set; }
        public int? NumberOfDWLRwithTelemetry { get; set; }
        public string AppTypeCatDesc { get; set; }
        public string RefNOCNumber { get; set; }
        public int? FinalTotalStructure { get; set; }// For Show On View InspectionSummary of Readonly Teable After Eo Verification

        public SelfComplianceDetail SCDetails { get; set; }
        public List<SelfCompPZDetails> ListPZDetails { get; set; }
        public List<SelfCompKeyWellDetail> ListKWDetail { get; set; }
        public SelfInspection()
        {
            SCDetails = new SelfComplianceDetail();
            ListPZDetails = new List<SelfCompPZDetails>();
            ListKWDetail = new List<SelfCompKeyWellDetail>();
        }
    }
}