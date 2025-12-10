using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Common.EAC
{
    public class EAC_EligibilityCheck : CommonDateByOn
    {
        public int ID { get; set; }
        public int AppPurposeCode { get; set; }
        public int GWUtilizationPurposeCode { get; set; }
        public int AreaTypeCategoyCode { get; set; }
        public int QuantumLB { get; set; }
        public int QuantumUB { get; set; }
        public int EAC_TypeCode { get; set; }
    }
}
