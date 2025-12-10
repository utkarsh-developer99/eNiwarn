using eNiwarn.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Admin.Form
{
    public class Ad_BreakupOfWaterRequirement : CommonDateByOn
    {
        public int BreakupOfWaterRequirementCode { get; set; }
        public int StateCode { get; set; }
        public bool DivChecked { get; set; }

        public bool IndustrialActivity { get; set; }
        public bool ResidentialDomestic { get; set; }
        public bool GreenbeltDevelopment_EnvironmentMaintenance { get; set; }
        public bool OtherUse { get; set; }

    }
}
