using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Common
{
    public class AreaType : CommonDateByOn
    {
        public int AreaTypeCode { get; set; }
        public string? AreaTypeDesc { get; set; }
    }
}
