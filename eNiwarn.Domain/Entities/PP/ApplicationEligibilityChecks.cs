using eNiwarn.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.PP
{
    public class ApplicationEligibilityChecks : CommonDateByOn
    {
        public int ID { get; set; }
        public int AppTypeCode { get; set; }
        public int AppPurposeCode { get; set; }
        public int AppSubTypeCode { get; set; }
        public int AppTypeCatCode { get; set; }
        public int GWUtilizationPurposeCode { get; set; }
        //public int QuantumLB { get; set; } 
        public decimal QuantumTotal { get; set; }
        public decimal QuantamProposed { get; set; }
        //public int QuantumUB { get; set; } 
        //public int QuantumProposedLB { get; set; } 
        //public int QuantumProposedUB { get; set; } 
        public char isMSME { get; set; }
        public int MSMETypeCode { get; set; }
        public int AreaTypeCategoyCode { get; set; }
        public char isPackagedIndustry { get; set; }
        public char isDrinkingDomesticUse { get; set; }
        public char isRestrictedCategory { get; set; }
        public string? Status { get; set; }
        public string? Remark { get; set; }
        public int StateCode { get; set; }
        public int DistrictCode { get; set; }
        public int SubDistrict { get; set; } 
        public bool ConstructionUse { get; set; }
        public bool DewateringUse { get; set; }
        public bool drinkingDomesticUse { get; set; }
        public int WaterQualityCode { get; set; }
        //public string? AppEligibilityStatus { get; set; }
    }
}
