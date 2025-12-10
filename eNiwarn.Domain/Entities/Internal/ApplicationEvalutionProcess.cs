using eNiwarn.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Internal
{
    public class ApplicationEvalutionProcess : CommonDateByOn
    {
        public long ApplicationCode { get; set; }
        public long ApplicationNumber { get; set; }
        public long RechargeProposedPerannum { get; set; }
        public long SiteFallsArea { get; set; }
    }
}
