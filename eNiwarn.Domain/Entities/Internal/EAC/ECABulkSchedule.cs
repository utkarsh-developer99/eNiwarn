using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Internal.EAC
{
    public class ECABulkSchedule
    {

        public string ApplicationCode { get; set; }
        public string EAC_ScheduleID { get; set; }
        public string EAC_ID { get; set; }
        public string EAC_ActionHistoryID { get; set; }

        public string EAC_Date { get; set; }
        public int EAC_TimeSlotID { get; set; }
        public string Email_Content { get; set; }
        [Required]
        public int EAC_MeetingModeTypeCode { get; set; }
        //[Required]
        public string? WebexLink { get; set; }
        [Required]
        public string? EAC_No { get; set; }
        //[Required]
        public string? EAC_MeetingNo { get; set; }
        //[Required]
        public string? EAC_MeetingPassword { get; set; }



        public string EAC_ActionHistoryID_ACC { get; set; }
        public string Remarks { get; set; }
    }
}
