using eNiwarn.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.PP
{
    public class NBCData : CommonDateByOn
    {
        public string QueryDetail { get; set; }
        public List<NBCDataDetail> NBCDataDetails { get; set; }
        public List<NonNBCDataDetail> NonNBCDataDetails { get; set; }
        public NBCData()
        {
            NBCDataDetails = new List<NBCDataDetail>();
            NonNBCDataDetails = new List<NonNBCDataDetail>();
        }

    }
    public class NBCDataDetail
    {
        public int ApplicationNBCResidentialID { get; set; }
        public long ApplicationCode { get; set; }

        public string DecodeId { get; set; }
        public int AccommodationTypeCode { get; set; }
        public int IncomeCategoryCode { get; set; }
        public int NoOfDwellingUnits { get; set; }
        public int Population { get; set; }
        public int RateFreshWaterLPCD { get; set; }
        public string DemandFreshWaterLPCD { get; set; }
        public int RateTreatedWaterLPCD { get; set; }
        public string DemandTreatedWaterLPCD { get; set; }
        public string TotalFreshWaterRequirementKLD { get; set; }
        public string TotalTreatedWaterRequirementKLD { get; set; }
        public string TotalRequirementKLD { get; set; }
        public string TotalPopulationWithUnits { get; set; }
        public bool IsDeleted { get; set; }
        public bool isActive { get; set; }
        public int CreatedBy { get; set; }
        public string CreatedOn { get; set; }
        public int ModifiedBy { get; set; }
        public string ModifiedOn { get; set; }
        public string AccommodationType { get; set; }
        public string IncomeCategory { get; set; }
    }

    public class NonNBCDataDetail
    {

        public string ApplicationNBCNonResCode { get; set; }
        public string ApplicationCode { get; set; }
        public string DecodeId { get; set; }
        public string BuildingTypeCode { get; set; }
        public string Population { get; set; }
        public string RateFreshWaterLPCD { get; set; }
        public string DemandFreshWaterLPCD { get; set; }
        public string RateTreatedWaterLPCD { get; set; }
        public string DemandTreatedWaterLPCD { get; set; }
        public string TotalFreshWaterRequirementKLD { get; set; }
        public string TotalTreatedWaterRequirementKLD { get; set; }
        public string TotalRequirementKLD { get; set; }
        public bool IsDeleted { get; set; }
        public bool isActive { get; set; }
        public int CreatedBy { get; set; }
        public string CreatedOn { get; set; }
        public int ModifiedBy { get; set; }
        public string ModifiedOn { get; set; }
        public string BuildingType { get; set; }

    }
}
