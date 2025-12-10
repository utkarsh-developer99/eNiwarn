using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Common
{
    public class CommonDateByOn
    {
        public long CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; } 
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool isActive { get; set; }
        public string ErrorMessage { get; set; }
        public long OutputID { get; set; }
        public string DecodeId { get; set; }

    }
}
