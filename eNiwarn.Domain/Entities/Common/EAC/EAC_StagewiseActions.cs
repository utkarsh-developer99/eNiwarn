using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Common.EAC
{
    public class EAC_StagewiseActions : CommonDateByOn
    {
        public int EAC_StageID { get; set; }
        public int EAC_ActionID { get; set; }
        public int NextStageID { get; set; }
        public string ActionStatus { get; set; }
    }
}
