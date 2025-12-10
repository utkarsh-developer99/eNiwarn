using eNiwarn.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.PP
{
    public class ApplicationProposedGWStructure : CommonDateByOn
    {
        public long AppProposedGWStructureID { get; set; }
        public long ApplicationCode { get; set; }
        public int NumberOfProposedStructures { get; set; }
        public int TypeOfStructureProposed { get; set; }

        public string TypeOfAbstStructDesc { get; set; }

        public int Proposed_BWCount { get; set; }
        public int Proposed_TWCount { get; set; }
        public int Proposed_DWCount { get; set; }
        public int Proposed_DCBCount { get; set; }
        public int Proposed_MPCount { get; set; }
        public int Proposed_MPuCount { get; set; }
        public string? StrModifiedOn { get; set; }
    }
}
