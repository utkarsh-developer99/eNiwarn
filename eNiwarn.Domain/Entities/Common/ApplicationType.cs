using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Common
{
    public class ApplicationType : CommonDateByOn
    {
        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public int AppTypeCode { get; set; }
        public string? AppTypeDesc { get; set; }
        public string? AppTypeShortName { get; set; }
    }
}
