using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Common
{
    public class WaterQuality : CommonDateByOn
    {
        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public int WaterQualityCode { get; set; }
        public string? WaterQualityDesc { get; set; }
    }
}
