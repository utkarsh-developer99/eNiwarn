using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.PP.SelfCompliance
{
    public class OtherReport
    {
        public Guid SelfComplianceID { get; set; }
        public long AppCode { get; set; }
        public string WARIsSubmitted { get; set; }
        public bool WAuditReportIsSubmitted { get; set; }
        public string AttachmentFileData { get; set; }
        public IFormFile AttachmentFile { get; set; }
        public string TreatedWaterUse { get; set; }
        public bool TreatedWaterIsUsed { get; set; }
        public bool IsCheckboxChecked { get; set; }
        public string OtherAttachmentFileData { get; set; }
        public IFormFile OtherAttachmentFile { get; set; }
        public string Remarks { get; set; }
    }
}
