using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Common
{
    public class M_Renewal_Quantum_Conditions: CommonDateByOn
    {
        public int RenewalQuantumConditionId { get; set; }
        public  string RenewalQuantumCondition { get; set; }
          
    }
}
