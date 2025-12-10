using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Common
{
    public class Quantum : CommonDateByOn
    {
        public int QuantumCode { get; set; }
        public string? QuantumName { get; set; }
    }
}
