using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Common.SelfCompliance
{
    public class M_MonitoringStructureType: CommonDateByOn
    {
        public long MonitoringStructureTypeID { get; set; }
        public string MonitoringStructureTypeName { get; set; }
        public bool IsDeleted { get; set; }
        public string Mode { get; set; }
    }
}
