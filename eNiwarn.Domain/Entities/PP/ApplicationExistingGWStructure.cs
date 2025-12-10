using eNiwarn.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.PP
{
    public class ApplicationExistingGWStructure : CommonDateByOn
    {
        public long AppExistingGWStructure_ID { get; set; }
        public long ApplicationCode { get; set; }
        public int NumberofExistingStructures { get; set; }
        public int TypeofStructure { get; set; }
        public int YearOfConstruction { get; set; }
        public decimal DepthMeter { get; set; }
        public char WhetherFittedWithWaterMeter { get; set; }
        public string WhetherFittedWithWaterMeterDetail { get; set; }

        public string TypeOfAbstStructDesc { get; set; }

        public int Existing_BWCount { get; set; }
        public int Existing_TWCount { get; set; }
        public int Existing_DWCount { get; set; }
        public int Existing_DCBCount { get; set; }
        public int Existing_MPCount { get; set; }
        public int Existing_MPuCount { get; set; }
    }
}
