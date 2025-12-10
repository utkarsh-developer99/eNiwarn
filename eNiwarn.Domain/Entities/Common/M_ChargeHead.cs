using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Common
{
    public class M_ChargeHead
    {
        public int ChargeHeadID { get; set; }
        public string ChargeDesc { get; set; }
        public string ChargeShortName { get; set; }
        public bool isFixedCharge { get; set; }
    }
}
