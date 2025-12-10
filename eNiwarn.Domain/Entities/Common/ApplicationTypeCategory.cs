using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Common
{
    public class ApplicationTypeCategory : CommonDateByOn
    {
        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public int AppTypeCatCode { get; set; }
        public string? AppTypeCatDesc { get; set; }
        public int AppTypeCode { get; set; }
        public string? AppTypeDesc { get; set; }
        public string? ApplicationTypeDescription { get; set; }
        public char WaterBased { get; set; }
        public char ExemptionAllow { get; set; }
    }
}
