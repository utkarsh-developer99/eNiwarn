using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Common.SelfCompliance
{
    public class SelfComp_DueDateCondition : CommonDateByOn
    {
        public long DueDateConditionID { get; set; }
        public string ConditionName { get; set; }
        public int NoOfDays { get; set; }
        public string NOCValidityCheck { get; set; }
        public string DueDateDescription { get; set; }
        public DateTime ValidityFrom { get; set; }
        public DateTime ValidityTo { get; set; }
    }
}
