using eNiwarn.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.PP
{ 

    public class ApplicationDewateringProposedStructure : CommonDateByOn
    {
        public long AppProposedInfraDewateringStructureID { get; set; }
        public long ApplicationCode { get; set; }
        public int TypeOfStructureProposed { get; set; }
        public string? TypeOfAbstStructDesc { get; set; }
        public int TypeOfAbstStructCode { get; set; }

        public int StructureCount { get; set; }
    }

    public class ApplicationDewateringProposedStructureTr
    {
        public long ApplicationCode { get; set; }
        public int TypeOfAbstStructCode { get; set; }
        public int StructureCount { get; set; }
        public long CreatedBy { get; set; }
    }
}
