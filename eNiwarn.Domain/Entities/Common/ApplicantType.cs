using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Common
{
    public class ApplicantType :CommonDateByOn
    {
        public int ApplicantTypeCode { get; set; }
        public string? ApplicantTypeName { get; set; }
    }
}
