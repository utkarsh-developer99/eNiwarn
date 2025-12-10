using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Common
{
    public class WaterRequirementActivity : CommonDateByOn
    {
        public int WaterRequirementActivityCode { get; set; }
        public string? WaterRequirementActivityName { get; set; }
        public int WaterRequirementCategoryCode { get; set; }
        public int AppTypeCode { get; set; }
        public string? AppTypeDesc { get; set; }
        public string? WaterRequirementCategoryName { get; set; }


    }
}
