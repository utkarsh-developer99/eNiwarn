using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Common
{
    public class M_RechargeStructureType
    {
        public long RechargeStructureTypeCode { get; set; }
        public string? RechargeStructure { get; set; }
        public bool isActive { get; set; }
    }
}
