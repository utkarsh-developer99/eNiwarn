using eNiwarn.Domain.Entities.PP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Internal
{
    public class RaiseQueryDetail: ApplicationBasicDetails
    {
        public long UserID { get; set; }
        public string Query { get; set; }

        public Int64 ApplicationCode { get; set; }
        public string ApplicationNumber { get; set; }
        public string ProjectName { get; set; }
        public DateTime ReceiptDate { get; set; }
        public string AppTypeDesc { get; set; }
        public string AppPurposeDesc { get; set; }

        public Attachments attachments { get; set; }
    }
}
