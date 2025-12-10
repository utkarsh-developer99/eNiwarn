using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Common.SelfCompliance
{
    public class M_AquiferType : CommonDateByOn
    {
        public int AquiferTypeCode { get; set; }
        [Required]
        public string AquiferType { get; set; }
        public bool IsDeleted { get; set; }
        public string Mode { get; set; }

    }
}
