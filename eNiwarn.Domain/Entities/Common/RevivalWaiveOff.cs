using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Common
{
    public class RevivalWaiveOff
    {
        public long RevivalWOID { get; set; }
        public long ApplicationCode { get; set; }
        public bool IsRevivalFeeApplicable { get; set; }
        public string? RevivalWaiveOffRemarks { get; set; }
        public IFormFile? RevivalWaiveOffFilePdf { get; set; }
        public string? RevivalWaiveOffFilePath { get; set; }
        public bool? EOIsRevivalFeeApplicable { get; set; }
        public string? EORevivalWaiveOffRemarks { get; set; }
        public IFormFile? EoRevivalWaiveOffFilePdf { get; set; }
        public string? EORevivalWaiveOffFilePath { get; set; }
        public long? InternalUserId { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime? ModifyOn { get; set; }
    }
}
