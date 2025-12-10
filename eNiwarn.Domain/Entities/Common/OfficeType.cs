using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Common
{
    public class OfficeType : CommonDateByOn
    {
        [Required]
        public int OfficeTypeID { get; set; }
        [Required]
        public string OfficeTypeName { get; set; }
    }
}
