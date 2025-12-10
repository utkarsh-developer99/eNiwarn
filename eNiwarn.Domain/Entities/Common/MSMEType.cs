using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Common
{
    public class MSMEType : CommonDateByOn
    {
        public int MSMETypeCode { get; set; }
        public string? MSMETypeDesc { get; set; }
    }
}
