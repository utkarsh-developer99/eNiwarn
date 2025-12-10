using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Common.SelfCompliance
{
    public class M_PrincipalAquifer : CommonDateByOn
    {
        public int PrincipalAquiferCode { get; set; }
        public string PrincipalAquifer { get; set; }
        public bool IsDeleted { get; set; }
        public string Mode { get; set; }

    }
}
