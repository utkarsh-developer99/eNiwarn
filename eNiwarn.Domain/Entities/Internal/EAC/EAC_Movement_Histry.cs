using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Internal.EAC
{
    public class EAC_Movement_Histry
    {
        public int NewCountExternal { get; set; }
        public int NewCountInternal { get; set; }
        public int ScheduleCount { get; set; }
        public int ReScheduleCount { get; set; }
        public int DecisionCount { get; set; }
        public int RADCount { get; set; }
        public int RevisedReportCount { get; set; }
        public int ReScheduleRequestReceivedCount { get; set; }
        public int CompletedEAC { get; set; }
        public int ModificationEAC { get; set; }
        public int CancelEAC { get; set; }
    }
}
