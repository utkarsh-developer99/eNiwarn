using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.PP.SelfCompliance
{
    public class ApplicationNonCompliancePenalty
    {
        public Guid NCPID { get; set; }
        public long ApplicationCode { get; set; }
        public int PaymentHeadCode { get; set; }
        public int NoOfPenaltyCharged { get; set; }
    }
}
