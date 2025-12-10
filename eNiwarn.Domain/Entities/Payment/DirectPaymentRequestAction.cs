using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Payment
{
    public class DirectPaymentRequestAction
    {
        [Required]
        public int ActionID { get; set; }
        [Required]
        public string ActionDesc { get; set; }
    }
}
