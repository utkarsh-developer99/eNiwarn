using eNiwarn.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Admin.Form
{
    public class Ad_Attachments : CommonDateByOn
    {
        public int AttachmentsCode { get; set; }
        public int FormCode { get; set; }
        public int MaxSize_MB { get; set; }
        public string FormName { get; set; }
        public string AppTypeDesc { get; set; } 
        public string AppPurposeDesc { get; set; }
        public string AttachmentName { get; set; }
        public string AttachmentInfo { get; set; }
        public char RequiredFeild { get; set; }
        public string RequiredFeildName { get; set; }
        public string AttachmentShortName { get; set; }
        public string ActionDetail { get; set; }

       
    }
}
