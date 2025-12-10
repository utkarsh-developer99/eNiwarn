using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Common.EAC
{
    public class EAC_Stages : CommonDateByOn
    {
        public int EAC_StageID { get; set; }
        public string ECA_StageName { get; set; }
    }
}
