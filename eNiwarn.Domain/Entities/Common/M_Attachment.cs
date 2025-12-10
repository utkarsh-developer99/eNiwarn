using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Common
{
    public class M_Attachment:CommonDateByOn
    {
        public int AttachmentCode { get; set; }
        public string AttachmentName {  get; set; } 
        public int MaxSize_MB { get; set; }
        public int AppTypeCode {  get; set; }
        public String AppTypeDesc {  get; set; }
        public int AppPurposeCode {  get; set; }
        public String AppPurposeDesc {  get; set; }
        public long ModifiedBy { get; set; }
        public DateTime ModifiedOn { get; set; }
        public bool isActive { get; set; }
    }
}
