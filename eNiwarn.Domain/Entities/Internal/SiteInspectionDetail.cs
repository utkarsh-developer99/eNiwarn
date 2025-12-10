using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Internal
{
    public class SiteInspectionDetail
    {
        public long SiteInspectionID { get; set; }
        public long AppCode { get; set; }
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime? DateOfInspection { get; set; }
        public decimal? QuantumKLD { get; set; }
        public string? QuantumKLD_Remarks { get; set; }
        public int? Nos_DW { get; set; }
        public int? Nos_TW { get; set; }
        public int? Nos_BW { get; set; }
        public int? Nos_DCBW { get; set; }
        public string? NoOfStrucures_Remarks { get; set; }
        public int Nos_WellsDWLR { get; set; }
        public string? Nos_WellsDWLR_Remarks { get; set; }
        public int? WorkingStatusOfDWLR { get; set; }
        public string? WorkingStatusOfDWLR_Remarks { get; set; }
        public decimal? DeWateringKLD { get; set; }
        public string? DeWateringKLD_Remarks { get; set; }
        public int? Nos_Minepits { get; set; }
        public int? Nos_Pumps { get; set; }
        public string? Nos_MinePitsPumps_Remarks { get; set; }
        public int Nos_DeWateringStructresDWLR { get; set; }
        public string? NoOfDeWateringStrucure_Remarks { get; set; }
        public int? IsGWDataSubmitted { get; set; }
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime? GWDataSubmittedUpto { get; set; }
        public string? GWDataSubmitted_Remarks { get; set; }
        public int? Nos_PZ { get; set; }
        public string? PZ_Remarks { get; set; }      
        //public int? Nos_PZWithDWLR { get; set; }
        //public int? Nos_PZWithTelemetry { get; set; }
        //public string? NosOfPZ_Remarks { get; set; }

        ////////////////////////////////////////////////////


        public int? IsWaterLevelDataSubmitted { get; set; }
        public string? IsWaterLevelDataSubmitted_Remarks { get; set; }
        public int? IsWaterQualityDataSubmitted { get; set; }
        //[Range(1900, 2099, ErrorMessage = "Please enter a year between 1900 and 2099.")]
        //[RegularExpression(@"^\d{4}$", ErrorMessage = "Please enter a valid 4-digit year.")]

        public string? WaterQualityDataSubmittedUpto { get; set; }
        public string? WaterQualityDataSubmitted_Remarks { get; set; }
        public int? Nos_WellMonitoredAround { get; set; }
        public string? WellMonitored_Remarks { get; set; }
        public int? IsWLWellsDataSubmittedRO { get; set; }
        public string? WLWellsData_Remarks { get; set; }
        public decimal? RechargeKLY { get; set; }
        public string? ReahcrageKLY_Remarks { get; set; }

        public int NoOfRechargeStructuresInside { get; set; }
        public string? NoOfRechargeStructuresInside_Remarks { get; set; }
        public int NoOfRechargeStructuresOutside { get; set; }
        public string? NoOfRechargeStructuresOutside_Remarks { get; set; }
        public int? IsSTPInstalled { get; set; }
        public string? STPInstalled_Remarks { get; set; }
        public string? DeWateringActivities { get; set; }
        public string? DeWateringActivities_Remarks { get; set; }

        //final 

        public IFormFile? STP_ETP_FormFile { get; set; }
        public string? PhotoPath_STP { get; set; }
        public int? StatusofNOCComplianceCode { get; set; }
        public string? StatusofNOCComplianceName { get; set; }
        public string? NonComplianceReason { get; set; }
        public int? ActionAgainstIndustry { get; set; }
        public string? ActionTakenDetailbyRD { get; set; }
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime? ShowCauseNoticeDate { get; set; }
        public string? FollowUpActionTaken { get; set; }
        public int? IsEligibleForRebate { get; set; }
        public int? RecommendedRenewal { get; set; }
        public int? ActionId { get; set; }
        public string? EO_Remarks { get; set; }
        public string? HOD_Remarks { get; set; }


        public DateTime SubmittedOn { get; set; }
        public DateTime CreatedOn { get; set; }
        public long CreatedBy { get; set; }
        public DateTime ModifiedOn { get; set; }
        public long ModifiedBy { get; set; }
        public bool isActive { get; set; }
        public bool? IsSubmit { get; set; }


    }
}
