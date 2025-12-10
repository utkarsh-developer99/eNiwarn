using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Internal.Report
{
    public class NOCAPPendingCharge
    {
        public int OfficeID { get; set; }
        public int ActionId { get; set; }
        public int EOAction { get; set; }
        public int ApplicationTypeCode { get; set; }
        public int Approved { get; set; }
        public int EOPending { get; set; }
        public int HODPending { get; set; }
        public int AppType { get; set; }
        public string? AppTypeDesc { get; set; }
    }
}
