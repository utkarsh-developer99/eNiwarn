using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Common.SelfCompliance
{
    public class M_MajorAquifer : CommonDateByOn
    {
        public int MajorAquiferCode { get; set; }
        [Required]
        public string MajorAquifer { get; set; }
        public bool IsDeleted { get; set; }
        public string Mode { get; set; }

    }
}
