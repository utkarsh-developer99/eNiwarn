using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Common
{
    public class GWRequirement : CommonDateByOn
    {
        public int GWActivityCode { get; set; }
        public string? GWActivityName { get; set; }
        public string? WaterRequirementCategoryName { get; set; }
        public int WaterRequirementCategory { get; set; }
        public string? GWRE24 { get; set; }
        public string? GWRE23 { get; set; }
        public string? GWRE22 { get; set; }
        public string? GWRE20 { get; set; }
        public int? NewAreaTypeCatCode { get; set; }
        public string? TicketReference { get; set; }
    }
}
