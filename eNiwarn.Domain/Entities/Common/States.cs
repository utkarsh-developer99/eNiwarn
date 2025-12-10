using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Common
{
    public class States
    {
        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public int StateCode { get; set; }
        public string? StateName { get; set; }
        public string? StateShortName { get; set; }
        public int isActive { get; set; }
        public int isProjectActive { get; set; }
    }
}
