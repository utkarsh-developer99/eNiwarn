using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Common
{
    public class Forms : CommonDateByOn
    {
        public int FormCode { get; set; }
        public string? FormName { get; set; }
        public int AppTypeCode { get; set; }
        public string? AppTypeDesc { get; set; }
        public int QuantumCode { get; set; }
        public string? QuantumName { get; set; }
        public int AppPurposeCode { get; set; }
        public string? AppPurposeDesc { get; set; }
        public int ActivityCode { get; set; }
        public string? ActivityName { get; set; }
    }
}
