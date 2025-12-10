using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Common.EAC
{
    public class EAC_Types : CommonDateByOn
    {
        public int EAC_TypeCode { get; set; }
        public string EAC_Type { get; set; }
    }
}
