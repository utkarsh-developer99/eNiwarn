using eNiwarn.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Internal.EAC
{
    public class EAC_ActionHistory : CommonDateByOn
    {
        public int EAC_ActionHistoryID { get; set; }
        public int EAC_ID { get; set; }
        public int EAC_StageID { get; set; }
        public int EAC_ActionID { get; set; }
        public string Remarks { get; set; }
        public int RRCount { get; set; }
        public DateTime ActionDate { get; set; }
        public DateTime LastActionDate { get; set; }
    }
}
