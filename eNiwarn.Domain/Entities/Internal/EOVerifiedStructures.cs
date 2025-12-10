using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Internal
{
    public class EOVerifiedStructures
    {
        public long Id { get; set; }
        public long ApplicationCode { get; set; }
        public int Existing_BWCount { get; set; }
        public int Existing_TWCount { get; set; }
        public int Existing_DWCount { get; set; }
        public int Existing_DCBCount { get; set; }
        public int Existing_MPCount { get; set; }
        public int Existing_MPuCount { get; set; }
        public int Proposed_BWCount { get; set; }
        public int Proposed_TWCount { get; set; }
        public int Proposed_DWCount { get; set; }
        public int Proposed_DCBCount { get; set; }
        public int Proposed_MPCount { get; set; }
        public int Proposed_MPuCount { get; set; }
        public int NoOfExistingGWAbstractionStructures { get; set; }
        public int NoOfProposedGWAbstractionStructures { get; set; }
        public int TotalNoOfGWAbstractionStructures { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime ModifiedOn { get; set; }
    }
}
