using eNiwarn.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Admin.Form
{
    public class Ad_GroundwaterAbstractionStructureExisting : CommonDateByOn
    {
        public int GroundwaterAbstractionStructureExistingCode { get; set; }
        public int StateCode { get; set; }
        public bool DivChecked { get; set; }

        public bool NumberOfExistingStructures { get; set; }
        public bool TypeOfStructure { get; set; }
        public bool YearOfConstruction { get; set; }
        public bool DepthMeter { get; set; }
        public bool DiameterMM { get; set; }
        public bool DepthToWaterLevel { get; set; }
        public bool Discharge { get; set; }
        public bool OperationalDays { get; set; }
        public bool ModeOfLift { get; set; }
        public bool HorsePowerOfPump { get; set; }
        public bool WhetherFittedWithWaterMeter { get; set; }
        public bool WhetherPermissionRegisteredWithCGWA { get; set; }
        public bool IfSoDetailsThereOf { get; set; }


    }
}
