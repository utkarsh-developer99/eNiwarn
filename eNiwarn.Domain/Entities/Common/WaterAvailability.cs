using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Common
{
    public class WaterAvailability : CommonDateByOn
    {
        public int WACode { get; set; }
        public string? WAName { get; set; }
    }
}
