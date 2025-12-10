using eNiwarn.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Admin.Form
{
    public class Ad_WaterRequirementOfDetails : CommonDateByOn
    {
        public int WaterRequirementOfDetailsCode { get; set; }
        public int StateCode { get; set; }
        public bool DivChecked { get; set; }
        public bool GroundWaterRequirement { get; set; }
        public bool SurfaceWaterAvailable { get; set; }
        public bool WaterSupplyFromAnyAgency { get; set; }
        public bool RecycledWaterUsage { get; set; }

    }
}
