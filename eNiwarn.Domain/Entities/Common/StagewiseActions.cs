using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Common
{
    //public class ActionStatus : CommonDateByOn
    //{
    //    public int ActionStatus_ID { get; set; }
    //    public string? StatusName { get; set; }
    //}

    public class StagewiseActions : CommonDateByOn
    {
        public int StageID { get; set; }
        public int ActionID { get; set; }
        public string? ActionStatus { get; set; }
    }
}
