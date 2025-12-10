using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.ChargeRevision
{
    public class CRCProcess
    {
        public long CRCProcessId { get; set; }
        public long ChargeRevisionId { get; set; }
        public long ApplicationCode { get; set; }
        [DataType(DataType.MultilineText)]
        public string ReasonForImpositionofEC { get; set; }
        [DataType(DataType.MultilineText)]
        public string ReasonForImpositionofPenalty { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }

    }
}
