using eNiwarn.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Common
{
    public class ApplicationPurpose : CommonDateByOn
    {
        public int AppPurposeCode { get; set; }
        public string? AppPurposeDesc { get; set; }
    }
}
