using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Common
{
    public class DoubleTaxation: CommonDateByOn
    {
        public int DoubleTaxationId { get; set; }
        public string DoubleTaxationDescription { get; set; } 
    }
}
