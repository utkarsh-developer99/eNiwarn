using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Common
{
    public class WaterRequirementCategory : CommonDateByOn
    {
        public int WaterRequirementCategoryCode { get; set; }
        public string? WaterRequirementCategoryName { get; set; }
    }
}
