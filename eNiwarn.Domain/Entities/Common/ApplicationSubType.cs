using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Common
{
    public class ApplicationSubType : CommonDateByOn
    {
        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public int AppSubTypeCode { get; set; }
        public int AppTypeCode { get; set; }
        public string? AppSubTypeName { get; set; }
    }
}
