using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.PP.SelfCompliance
{
    public class SelfComplianceDetailPart2
    {
        public Guid SelfCompliancePart2ID { get; set; }
        public Guid SelfComplianceID { get; set; }
        public long AppCode { get; set; }
        public int ApplicationTypeCode { get; set; }
        public string ApplicationTypeName { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public string PZ_isConstructed { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public int? PZ_isConstructed_Part2 { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please enter valid integer Number")]
        public int PZ_NoOfStructures_Part2 { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public string PZ_Remarks_Part2 { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public string AddlKeyWells_isConstructed { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public bool? AddlKeyWells_isConstructed_Part2 { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public int AddlKeyWell_NoOfStructures_Part2 { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public string AddlKeyWells_Remarks_Part2 { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public string WaterQuality { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public bool? WQIsOk { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public string WaterQualityType { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        [Range(1, int.MaxValue, ErrorMessage = "Please enter valid integer Number")]
        public int WQNoOfSample { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public IFormFile WQAttacmentFile { get; set; }

        public string WQAttacmentFilePath { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public string WQRemarks { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public string FLMeter_isCalibrated { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public bool? FLMeter_isCalibrated_Part2 { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime? FLMeter_CalibrationDate_Part2 { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public IFormFile FLMeter_CalibrationCertFile { get; set; }

        public string FLMeter_CalibrationCertFilePath_Part2 { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public string FLMeter_Remarks_Part2 { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public string ARRWH_isImplemented { get; set; }

        public bool ARRWH_isImplemented_Part2 { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public IFormFile ARRWH_ReportFilePath { get; set; }

        public string ARRWH_ReportFilePath_Part2 { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public IFormFile ARRWH_PhotoFilePath { get; set; }

        public string ARRWH_PhotoFilePath_Part2 { get; set; }
        public decimal ARRWH_PhotoFile_Latitude { get; set; }
        public decimal ARRWH_PhotoFile_Longitude { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public string ARRWH_Remarks_Part2 { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public string STP_isInstalled { get; set; }

        public bool STP_isInstalled_Part2 { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public IFormFile STP_PhotoFilePath { get; set; }

        public string STP_PhotoFilePath_Part2 { get; set; }
        public decimal STP_PhotoFile_Latitude { get; set; }
        public decimal STP_PhotoFile_Longitude { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public string STP_Remarks_Part2 { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public string ETP_isInstalled { get; set; }
        public bool ETP_isInstalled_Part2 { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public IFormFile ETP_PhotoFilePath { get; set; }

        public string ETP_PhotoFilePath_Part2 { get; set; }
        public decimal ETP_Photo_Latitude { get; set; }
        public decimal ETP_Photo_Longitude { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public string ETP_Remarks_Part2 { get; set; }
         
        public IFormFile? AnyOtherAttachmentFilePath { get; set; }

        public string AnyOtherAttachmentFilePath_Part2 { get; set; }
        public string? Remarks_Part2 { get; set; }
        public bool isActive { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public int ModifiedBy { get; set; }
        public DateTime ModifiedOn { get; set; }
        public string PZDetails { get; set; }
        public string KWDetails { get; set; }
        public int? StateCode { get; set; }
        public Guid SelfInspectionID { get; set; }
        public List<SelfCompPZDetails> ListPZDetails { get; set; }
        public List<SelfCompKeyWellDetail> ListKWDetail { get; set; }
        public SelfComplianceDetailPart2()
        {
            ListPZDetails = new List<SelfCompPZDetails>();
            ListKWDetail = new List<SelfCompKeyWellDetail>();
        }
    }
}
