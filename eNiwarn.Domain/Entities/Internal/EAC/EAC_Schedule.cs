using eNiwarn.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Internal.EAC
{
    public class EAC_Schedule : CommonDateByOn
    {
        public long ApplicationCode { get; set; }
        public int EAC_ScheduleID { get; set; }
        public int EAC_ID { get; set; }
        public int EAC_ActionHistoryID { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime EAC_Date { get; set; }

        public DateTime NewScheduleDate { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public int EAC_TimeSlotID { get; set; }
        
        public int TimeSlotID { get; set; }
        
        [Required(ErrorMessage = "This field is mandatory to fill.")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string Email_Content { get; set; }
        
        public DateTime EmailSentDate { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        [Url(ErrorMessage = "Invalid Web link")]
        public string WebexLink { get; set; }
        
        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public int EAC_MeetingModeTypeCode { get; set; }

        public string EAC_MeetingModeTypeName { get; set; }
        public string TimeSlot { get; set; }
        public bool isAccepted { get; set; }
        public int ButtionAction { get; set; }
        public int EAC_ActionHistoryID_ACC { get; set; }
        public string Query { get; set; }
        public string ECA_StageName { get; set; }
        public string UserName { get; set; }

        public string EAC_No{get; set;}
        public string EAC_MeetingNo{get;set;}
        public string EAC_MeetingPassword{get;set;}
        public string JavascriptToRun { get; set; }

        public string EAC_Action { get; set; }
        public DateTime ActionDate { get; set; }
        public int SrNo { get; set; }
        public string? Remarks { get; set; }
        public bool? ByPassRescheduleCount { get; set; }
        public string? EmailBCC { get; set; }
        public string EAC_No_Prefix { get; set; }
        public int? OnlineEACCount { get; set; }
        public int? OfflineEacCount { get; set; }
        public string FilePath { get; set; }
		public bool? IsEAC_Schedule { get; set; }
    }
}
