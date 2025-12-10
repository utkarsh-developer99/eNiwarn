using eNiwarn.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Admin.Form
{
    public class Ad_GroundwaterAbstractionStructureProposed :  CommonDateByOn
    {
        public int GroundwaterAbstractionStructureProposedCode { get; set; }
        public int StateCode { get; set; }
        public bool DivChecked { get; set; }

        public bool NumberOfProposedStructures { get; set; }
        public bool TypeOfStructureProposed { get; set; }
        public bool YearOfConstructionProposed { get; set; }
        public bool DepthMeterProposed { get; set; }
        public bool DiameterMMProposed { get; set; }
        public bool DepthToWaterLevelProposed { get; set; }
        public bool DischargeProposed { get; set; }
        public bool OperationalHoursProposed { get; set; }
        public bool OperationalDaysProposed { get; set; }
        public bool ModeOfLiftProposed { get; set; }
        public bool HorsePowerOfPumpProposed { get; set; }
        public bool WhetherFittedWithWaterMeterProposed { get; set; }
        public bool WhetherPermissionRegisteredWithCGWAProposed { get; set; }
        public bool IfSoDetailsThereOfProposed { get; set; }


    }
}
