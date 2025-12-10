using eNiwarn.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Admin.Form
{
    public class Ad_ApplicationBasicDetails : CommonDateByOn
    {
        public int ApplicationBasicDetailsCode { get; set; }
        public int StateCode { get; set; }
        //   [Required]
        public bool DivChecked { get; set; }
        //  [Required]
        public bool CompanyName { get; set; }
        //  [Required]
        public bool AppPurposeCode { get; set; }
        // [Required]
        public bool AppTypeCode { get; set; }
        public bool WaterQualityType { get; set; }
        public bool AppTypeCategory { get; set; }
    }
}
