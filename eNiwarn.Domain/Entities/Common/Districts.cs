using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Common
{
    public class Districts
    {
        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public int DistrictCode { get; set; }
        public int StateCode { get; set; }
        public string DistrictName { get; set; }
        public int isActive { get; set; }
        public int isProjectActive { get; set; }
    }
}
