using eNiwarn.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Grievance
{

    public class GrievanceActionStatus:CommonDateByOn
    {
        public int ActionID { get; set; }
        public string ActionDesc { get; set; }
        public eNiwarn.Domain.Entities.Common.EnumComman.FlagYesNo IsActive { get; set; }
    }

}
