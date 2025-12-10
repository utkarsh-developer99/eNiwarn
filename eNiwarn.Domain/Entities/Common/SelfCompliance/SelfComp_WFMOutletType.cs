using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Common.SelfCompliance
{
    public class SelfComp_WFMOutletType : CommonDateByOn
    {
        public int WFMOutletTypeCode { get; set; }
        public string WFMOutletType { get; set; }
    }
}
