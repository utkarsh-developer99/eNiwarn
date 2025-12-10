using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Common
{
    public class M_NBCBuildingType : CommonDateByOn
    {
        public int BuildingTypeCode { get; set; }
        public string BuildingType { get; set; }
        public int FreshWaterLPHD { get; set; }
        public int TreatedWaterLPHD { get; set; }
        public int TotalConsumptionLPHD { get; set; }
    }
}
