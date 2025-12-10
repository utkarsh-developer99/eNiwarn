using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Common
{
    public class M_ComplianceStatus
    {
        public long ComplianceStatusCode { get; set; }
        public string? ComplianceStatus { get; set; }
        public bool isActive { get; set; }
    }
}
