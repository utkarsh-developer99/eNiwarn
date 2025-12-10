using eNiwarn.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.PP
{
    public class ApplicationMaster : CommonDateByOn
    {
        public long ApplicationCode { get; set; }
        public string ApplicationNumber { get; set; }
        public long CompanyCode { get; set; }
        public int ApplicationPurposeCode { get; set;}
        public int ApplicationTypeCode { get; set;}
        public int ApplicationTypeCatCode { get; set;}
        public int WaterQualityTypeCode { get; set;}
        public string LocAddress { get; set;}
        public int LocStateCode { get; set;}
        public int LocDistrictCode { get; set;}
        public int locAreaTypeCode { get; set;}
        public int LocBlockTownCode { get; set;}
        public long LocVillageWardCode { get; set;}
        public decimal LocLat { get; set;}
        public decimal LocLong { get; set;}
        public byte isMSME { get; set;}
        public char MSMETypeCode { get; set;}
        public char isWetLandArea { get; set;}
        public int GWUtilizationPurposeCode { get; set;}
        public char isExistingNOC { get; set;}
        public DateTime DateofCommencementExistingNOC { get; set;}
        public decimal WR_ExistGWRequirement { get; set;}
        public decimal WR_PropGWRequirment { get; set;}
        public decimal WR_ExistSurfaceWaterRequirment { get; set;}
        public decimal WR_PropSurfaceWaterRequirment { get; set;}
        public decimal WR_ExistWaterSupplyAgency { get; set;}
        public decimal WR_PropWaterSupplyAgency { get; set;}
        public decimal WR_ExistRecycledWater { get; set;}
        public decimal WR_PropRecycledWater { get; set;}
        public decimal WR_Brkup_ExistIndActivity { get; set;}
        public decimal WR_Brkup_PropIndActivity { get; set;}
        public decimal WR_Brkup_OpDaysIndActivity { get; set;}
        public decimal WR_Brkup_ExistDomesticActivity { get; set;}
        public decimal WR_Brkup_PropDomesticActivity { get; set;}
        public int WR_Brkup_OpDaysDomesticActivity { get; set;}
        public decimal WR_Brkup_ExistGreenBelt { get; set;}
        public decimal WR_Brkup_PropGreenBelt { get; set;}
        public int WR_Brkup_OpDaysGreenBelt { get; set;}
        public decimal WR_Brkup_ExistOtherUses { get; set;}
        public int WR_Brkup_OpDaysOtherUses { get; set;}
        public int GWStructure_NoExisting { get; set;}
        public int GWStructure_NoProposed { get; set;}

    }
}
