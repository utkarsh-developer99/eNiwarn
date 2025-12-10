using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Common
{
    public class GWUtilizationFor : CommonDateByOn
    {
        public int WeatherGWUtilizationCode { get; set; }
        public string WeatherGWUtilizationDesc { get; set; }
    }
}
