using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Common.SelfCompliance
{
    public class M_MonitoringType: CommonDateByOn
    {
        public long MonitoringTypeID {  get; set; } 
        public string MonitoringTypeName {  get; set; }
        public bool IsDeleted { get; set; }
        public string Mode { get; set; }
    }
}
