using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Common
{
    public class NBCResidential
    {
        public int NBCResidentialCode { get; set; }
        public int IncomeCategoryCode { get; set; }
        public int PopulationLB { get; set; }
        public int PopulationUB { get; set; }
        public int FreshWaterPerCapitaPerDayMin { get; set; }
        public int FreshWaterPerCapitaPerDayMax { get; set; }
        public int TreatedWaterPerCapitaPerDay { get; set; }
        public bool isActive { get; set; }
    }
}
