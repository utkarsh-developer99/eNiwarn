using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.ChargeRevision
{
    public class CRCSchedule
    {
        public long CRCScheduleId { get; set; }
        public long  ChargeRevisionId { get; set; }
        public long ApplicationCode { get; set; }

        //[Required]
        [Url(ErrorMessage = "Invalid Web link")]
        public string? MeetingLink { get; set; }
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime ScheduleDate { get; set; }
        public string ScheduleTime { get; set; }
        public string MeetingId { get; set; }
        public string MeetingIdType { get; set; }
        public string? MeetingPassword { get; set; } 
        public string? CCMail { get; set; }
        public string? Remarks { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public string? hdnCommitteeJsonData { get; set; }
        public string? hdnJsonData { get; set; }
        public List<eNiwarn.Domain.Entities.ChargeRevision.ChargeRevisionRequest> ListCRCRequest { get; set; }
        public List<eNiwarn.Domain.Entities.ChargeRevision.CRCScheduleCommittee> ListCRCCommittee { get; set; }
        public CRCSchedule()
        {
            ListCRCRequest = new List<ChargeRevisionRequest>();
            ListCRCCommittee=new List<CRCScheduleCommittee>();
        }

    }
}
