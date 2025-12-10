using eNiwarn.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.PP
{
    public class ApplicationDewateringExistingStructure :CommonDateByOn
    {
        public long AppExistingInfraDewateringStructure_ID { get; set; }
        public long ApplicationCode { get; set; }
       // public int NumberofExistingStructures { get; set; }
        public int TypeofStructure { get; set; }
        public int YearOfConstruction { get; set; }
        public decimal DepthMeter { get; set; }     
        public string TypeOfAbstStructDesc { get; set; }
    }
}
