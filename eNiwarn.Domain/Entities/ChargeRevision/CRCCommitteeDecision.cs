using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace eNiwarn.Domain.Entities.ChargeRevision
{
    public class CRCCommitteeDecision
    {
        public long CommitteeDecisionId { get; set; }
        public long ChargeRevisionId { get; set; }
        public long ApplicationCode { get; set; }
        public long CRCScheduleId { get; set; }
        public string CommitteeDeliberations { get; set; }
        public IFormFile CommitteeFile { get; set; }
        public string? CommitteeFilePath { get; set; }
        public string CommitteeRecommendation { get; set; }
        public int? StateCode { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public ChargeRevisionRequest chargeRevisionRequest { get; set; }
        public CRCCommitteeDecision()
        {
            chargeRevisionRequest = new ChargeRevisionRequest();
        }
    }
}
