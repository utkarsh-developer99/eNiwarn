using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Common
{
    public class LiftingDevice : CommonDateByOn
    {
        public int LiftingDeviceCode { get; set; }
        public string? LiftingDeviceDesc { get; set; }
    }
}
