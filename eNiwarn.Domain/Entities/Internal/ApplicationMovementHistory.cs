using eNiwarn.Domain.Entities.PP;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Internal
{
    public class ApplicationMovementHistory
    {
        public Int32 AppMovementHistoryID { get; set; }
        public long ApplicationCode { get; set; }
        public string ApplicationNumber { get; set; }
        public Int32 WorkflowID { get; set; }
        public Int32 WFStageID { get; set; }
        public Int32 StageID { get; set; }
        public Int32 ActionID { get; set; }
        public Int32 FromUserID { get; set; }
        public string FromUser { get; set; }
        public string FromUserMail { get; set; }
        public Int32 ToUserID { get; set; }
        public string ToUser { get; set; }
        public string ToUserMail { get; set; }
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime ReceiptDate { get; set; }
        public string Remarks { get; set; }
        public string Noting { get; set; }
        public string UserName { get; set; }
        public string StageName { get; set; }
        public string ActionName { get; set; }
        [DataType(DataType.Upload)]
        [Display(Name = "Upload File")]
        public string FilePath { get; set; }
        public IFormFile FileName { get; set; }
        public string ProjectName { get; set; }
        public int? HistoryType { get; set; }
        public string? OldFromUser { get; set; }
        public string? OldToUser { get; set; }


        //public static implicit operator ApplicationMovementHistory(ApplicationBasicDetails v)
        //{
        //    throw new NotImplementedException();
        //}
    }
}
