using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Common
{
    public class IntegratedType: CommonDateByOn
    {
        public long IntegratedTypeId {  get; set; }
        public string Name { get; set; }
        public string Description { get; set; } 
    }
}
