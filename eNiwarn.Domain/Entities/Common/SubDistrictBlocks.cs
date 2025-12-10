using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Common
{
    public class SubDistrictBlocks : CommonDateByOn
    {
        public int DistrictCode { get; set; }
        public int StateCode { get; set; }
        public int BlockCode { get; set; }
        public string BlockName { get; set; }
        public int BlockVersion { get; set; }
        public decimal LatMin { get; set; }
        public decimal LatMax { get; set; }
        public decimal LongMin { get; set; }
        public decimal LongMax { get; set; }

        public string LatLongRange { get { return (LatMin.ToString() + "|" + LatMax.ToString() + "|" + LongMin.ToString() + "|" + LongMax.ToString()); } }
    }
}
