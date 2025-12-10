using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.ChargeRevision
{
    public class CRCScheduleCommittee
    {
        public long CRCScheduleCommitteeId { get; set; }
        public long CRCScheduleId { get; set; }
        public long ApplicationCode { get; set; }
        public string Email { get; set; }
        public string MemberName { get; set; }
        public string Designation { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
    }
}
