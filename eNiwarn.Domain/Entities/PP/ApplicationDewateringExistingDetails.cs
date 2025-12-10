using eNiwarn.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.PP
{
    public class ApplicationDewateringExistingDetails : CommonDateByOn
    {
        public long ApplicationInfraDewateringCode { get; set; }
        public long ApplicationCode { get; set; }     
        public int DeWateringGWIntersected { get; set; }

        public decimal DepthToWaterLevelMBGL { get; set; }
        public decimal DepthDewateringProposedMBGL { get; set; }
        public int NoDaysForDewatering { get; set; }
        public decimal EstimatedGWQtyDewateredPerDay { get; set; }
        public decimal EstimatedGWQtyDewateredPerYear { get; set; }
        public string ProposedUtilizationOfDewatering { get; set; }
        public int NoOfExistingDewateringStructures { get; set; }
        public int NoOfProposedDewateringStructures { get; set; }

        public int NoOfMinePitsExisting { get; set; }
        public int NoOfMinePitsProposed { get; set; }
        public decimal TotalAreaOfPits { get; set; }

    }
}
