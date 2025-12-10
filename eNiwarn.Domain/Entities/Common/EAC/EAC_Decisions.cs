using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Common.EAC
{
    public class EAC_Decisions : CommonDateByOn
    {
        public int EAC_DecisionCode { get; set; }
        public string EAC_Decision { get; set; }
    }
}
