using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Internal
{
    public class PendancyReport
    {
        public int? RowNo { get; set; }
        public int? OfficeId { get; set; }
        public string? OfficeName { get; set; } 
        public int? BulkWaterSupply { get; set; }
        public int? Industry { get; set; }
        public int? Infrastructure { get; set; }
        public int? Mining { get; set; }
        public int? NOCAP_ChargeVerification { get; set; }
        public int? SiteInspection { get; set; }
        public int? ColumnTotal { get; set; }
        public string? StageName { get; set; }
        public int? TotalApplication { get; set; }
        public int? BulKWaterSuppy { get; set; }
        public int? AgricultureActivities { get; set; }
        public int? IndividualDomestic { get; set; }
        public string? ApplicationNumber { get; set; }
        public string? AppPurposeDesc { get; set; }
        public string? ProjectName { get; set; }
        public string? AreaTypeCatDesc { get; set; }
        public string? InternalTOUserName { get; set; }
        public long? ApplicationCode { get; set; }
        public decimal? QuantumKLD { get; set; }
        public DateTime? SubmittedDate { get; set; }
        public DateTime? ReceiptDate { get; set; }
        public string? StateName { get; set; }
        public string? DistrictName { get; set; }
        public int? DistrictCode { get; set; }
        public int? StateCode { get; set; }
        public string? AppTypeDesc { get; set; }
        public string? InternalFromUserName { get; set; }
        public string? UserName { get; set; }
        public int? UserID { get; set; }

        public int? OpeningBalance { get; set; }
        public int? Received { get; set; }
        public int? Completed { get; set; }
        public int? Pending { get; set; }
        public int? QueryRaise { get; set; }
        public int? Count_Total { get; set; }
        public int? WITHIN_0_5_DAYS { get; set; }
        public int? WITHIN_6_10_DAYS { get; set; }
        public int? WITHIN_11_15_DAYS { get; set; }
        public int? WITHIN_16_20_DAYS { get; set; }
        public int? WITHIN_21_30_DAYS { get; set; }
        public int? WITHIN_31_45_DAYS { get; set; }
        public int? WITHIN_46_60_DAYS { get; set; }
        public int? WITHIN_61_90_DAYS { get; set; }
        public int? WITHIN_91_120_DAYS { get; set; }
        public int? MORE_THAN_120_DAYS { get; set; }

	}
}
