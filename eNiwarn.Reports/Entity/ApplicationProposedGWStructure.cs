using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace eNiwarn.Report.Entity
{
    public class ApplicationProposedGWStructure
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
    }
}
