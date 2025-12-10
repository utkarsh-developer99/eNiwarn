using eNiwarn.Domain.Entities.Common;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.PP
{
    public class Attachments : CommonDateByOn
    {
        public long AttachmentID { get; set; }
        public long ApplicationCode { get; set; }
        public string AttachmentName { get; set; }
        public string AttachmentTypeCode { get; set; }
        public string? Remark { get; set; }
        
        public string NewFileName { get; set; }
        public string FilePath { get; set; }
        public IFormFile FileName { get; set; }
        public string OldPath { get; set; }
        public string EO_Remark { get; set; }
        public string ApplicationBasc { get; set; }
        public bool EO_IsValid { get; set; }
        public bool IsLatestDoc { get; set; }
        public int StateCode { get; set; }
        public UploadFile uploadFile { get; set; }
        public string FullPath { get; set; }
        public bool IsCheckedPDF { get; set; }
        public char IsMandatory { get; set; }
        public Attachments()
        {
            uploadFile = new UploadFile();
        }



    }
}
