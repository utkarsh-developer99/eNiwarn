using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Common
{
    public class M_NBCAccommodationType : CommonDateByOn
    {
        public int AccommodationTypeID { get; set; }
        public string AccommodationType { get; set; }
        public int Population { get; set; }
        public bool IsDeleted { get; set; }

    }
}
