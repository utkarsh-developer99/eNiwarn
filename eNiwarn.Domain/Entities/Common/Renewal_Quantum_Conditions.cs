using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Common
{
    public class Renewal_Quantum_Conditions:CommonDateByOn
    {
        public long RenewalQuantumConditionId { get; set; }
        public string RenewalQuantumCondition { get; set; }
        public bool IsDeleted { get; set; }
        public string Mode { get; set; }
    }
}
