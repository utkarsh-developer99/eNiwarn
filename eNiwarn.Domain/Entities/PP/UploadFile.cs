using eNiwarn.Domain.Entities.Common;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.PP
{
    public class UploadFile : CommonDateByOn
    {
        public long Id { get; set; }
        public long ApplicationCode { get; set; }
        public string? ReceiptId { get; set; }
        public string FileDrive { get; set; }
        public string FolderPath { get; set; }
        public string AttachmentName { get; set; }
        public string FileType { get; set; }
        public string Remark { get; set; }
        public string OldPath { get; set; }
        public bool IsDeleted { get; set; }
        public int StateCode { get; set; }
        public string FilePath { get; set; }
        public string NewFileName { get; set; }
        public IFormFile FileName { get; set; }
        public long InvoiceId { get; set; }
    }
}
