using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Common
{
    public class AreaTypeCategory : CommonDateByOn
    {
        public int AreaTypeCatCode { get; set; }
        public string? AreaTypeCatDesc { get; set; }
        public int AreaTypeCode { get; set; }
        public string? AreaTypeDescription { get; set; }
    }
}
