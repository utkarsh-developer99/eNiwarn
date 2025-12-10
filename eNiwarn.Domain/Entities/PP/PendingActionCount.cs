using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.PP
{
    public class PendingActionCount
    {
        public int RaisedCount { get; set; }
        public int ScheduleCount { get; set; }
        public int RevisedCount { get; set; }
        public int RADCount { get; set; }
        public int PaymentDetailsCount { get; set; }
        public int Total { get { return (RaisedCount + ScheduleCount + RevisedCount + PaymentDetailsCount + RADCount); } }
    }
}
