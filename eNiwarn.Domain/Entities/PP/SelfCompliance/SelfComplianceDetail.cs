using eNiwarn.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.PP.SelfCompliance
{

    public class SelfComplianceDetail : CommonDateByOn
    {
        public Guid SelfComplianceID { get; set; }
        public long AppCode { get; set; }
        public string ApplicationNumber { get; set; }
        public string NOCNumber { get; set; }
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime NOCStartDate { get; set; }
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime NOCEndDate { get; set; }

        public string ProjectName { get; set; }
        public int ApplicationTypeCode { get; set; }
        public string ApplicationTypeName { get; set; }
        public int AppSubTypeCode { get; set; }
        public string AppSubTypeName { get; set; }
        public decimal QuantumTotalPerDay { get; set; }
        public decimal AnnualQuantum { get; set; }
        public int ProposedGWStructureCount { get; set; }
        public int ExistingGWStructureCount { get; set; }
        public int StructureCount { get { return (ProposedGWStructureCount + ExistingGWStructureCount); } }

        public int NoOfMinePitsExisting { get; set; }
        public int NoOfMinePitsProposed { get; set; }
        public int TotalNoOfMinePits { get; set; }
        public bool VerifyData { get; set; }

        [Required]
        public string? WhetherWFMInstalled { get; set; }
        [Required]
        public int? WFMOutletTypeCode { get; set; }
        public string WFMOutletType { get; set; }


        public DateTime DueDatePart1 { get; set; }
        public bool? WFMInstalled { get; set; }
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Please enter valid integer Number")]
        public int? WFMInstalledNos { get; set; }
        public string? WFMRemarks { get; set; }
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Please enter valid integer Number")]
        public int? GWAbstractionStructuresNos { get; set; }
        [Range(0, int.MaxValue, ErrorMessage = "Please enter valid integer Number")]
        public int? ExistingStructuresNos { get; set; }
        [Range(0, int.MaxValue, ErrorMessage = "Please enter valid integer Number")]
        public int? ProposedStructureNos { get; set; }
        public int SelfCompStructureNos { get { return (Convert.ToInt32(ExistingStructuresNos + ProposedStructureNos)); } }
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Please enter valid integer Number")]
        public int? CommonOutletValue { get; set; }
        public int? TelementryInstalled { get; set; }
        public string? TelemetryRemarks { get; set; }
        public string? RemarksPart1 { get; set; }
        public DateTime? SubmitDatePart1 { get; set; }
        public DateTime DueDatePart2 { get; set; }
        public DateTime? SubmitDatePart2 { get; set; }
        public DateTime? DueDatePart3 { get; set; }
        public DateTime? SubmitDatePart3 { get; set; }
        public int? ComplianceStatusCode { get; set; }
        public bool? IsInspectionDone { get;set; }
        public int? InspectionBy { get;set; }
        public DateTime? InspectionDate { get; set; }
        public int? StateCode { get; set; }
        public decimal? QuantumKLD_abstraction { get; set; }
        public decimal? QuantumKLY_abstraction { get; set; }
        public decimal? QuantumKLD_dewatering { get; set; }
        public decimal? QuantumKLY_dewatering { get; set; }
        public decimal? QuantumKLD_Total { get; set; }
        public decimal? QuantumKLY_Total { get; set; }
        public bool? IsNoCap { get; set; }
        public long? NocapApplicationCode { get; set; }
        public string? SlianePartialOrComplete { get; set; }
        public int? AreaTypeCatCode { get; set; }
        public string? AreaTypeCatDesc { get; set;}
        public DateTime? WFM_Not_Installed_Date { get; set; }
        public SelfComplianceDetailPart2 SelfComplianceDetailPart2 { get; set; }
        public SelfComplianceDetailPart3 SelfComplianceDetailPart3 { get; set; }
        public TelemetryVendorDetail TelemetryVendorDetail { get; set; }
        public SelfComplianceDetail()
        {
            SelfComplianceDetailPart2 = new SelfComplianceDetailPart2();
            SelfComplianceDetailPart3 = new SelfComplianceDetailPart3();
            TelemetryVendorDetail = new TelemetryVendorDetail();
        }



    }

}