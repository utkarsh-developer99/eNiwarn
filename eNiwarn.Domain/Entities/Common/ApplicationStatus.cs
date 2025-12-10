using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Common
{
    public class ApplicationStatus : CommonDateByOn
    {
        public int AppStatusCode { get; set; }
        public string? AppStatusDesc { get; set; }
        public char FurtherActionRequired { get; set; }
    }
}
