using eNiwarn.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.PP
{
    //public class ApplicationWaterRequirement : CommonDateByOn
    //{
    //    public long AppWaterRequirementID { get; set; }
    //    public long ApplicationCode { get; set; }

    //    public string WaterRequirementActivityName { get; set; }
    //    public int WaterRequirementActivityCode { get; set; }
    //    public int WaterRequirementCategoryCode { get; set; }
    //    public decimal ExitingQuantumPerDay { get; set; }      
    //    public decimal ProposedQuantumPerDay { get; set; }
    //    public decimal QuantumTotalPerDay { get; set; }
    //    public int NoOfOperationalDays { get; set; }
    //    public decimal AnnualQuantum { get; set; }


    //}

    public class ApplicationWaterRequirements : CommonDateByOn
    {
        public int ApplicationCode { get; set; }
        public int IsDeleted { get; set; }
        public string Remark { get; set; }
        public string Status { get; set; }
        public List<ApplicationWaterRequirement> GroundWaterRequirement { get; set; }
        public List<ApplicationWaterRequirement> WaterAvailability { get; set; }
        public List<ApplicationWaterRequirement> WaterUsage { get; set; }
        public ApplicationWaterRequirements()
        {
            GroundWaterRequirement = new List<ApplicationWaterRequirement>();
            WaterAvailability = new List<ApplicationWaterRequirement>();
            WaterUsage = new List<ApplicationWaterRequirement>();
        }
    }

    public class ApplicationWaterRequirement
    {
        public long AppWaterRequirementID { get; set; }
        public long ApplicationCode { get; set; }
        public string DecodeId { get; set; }
        public string WaterRequirementActivityName { get; set; }
        public int WaterRequirementActivityCode { get; set; }
        public int WaterRequirementCategoryCode { get; set; }
        public decimal ExitingQuantumPerDay { get; set; }
        public decimal ExitingQuantumPerYear { get; set; }
        public decimal ProposedQuantumPerDay { get; set; }
        public decimal ProposedQuantumPerYear { get; set; }
        public decimal QuantumTotalPerDay { get; set; }
        public int NoOfOperationalDays { get; set; }
        public decimal AnnualQuantum { get; set; }

        public int AppTypeCode { get; set; }
        public string SortOrder { get; set; }
        public int GroupOrder { get; set; }
        public string ActivityClass { get { return WaterRequirementActivityName.Replace(" ", "").Replace("/",""); } }
        public int ChangeInQuantum { get; set; }

    }
}
