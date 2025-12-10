using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.ChargeRevision
{
    public class ChargeRevisionForReport
    {
        public long ChargeRevisionDetailId { get; set; }
        public long ChargeRevisionId { get; set; }
        public long ApplicationCode { get; set; }
        public string ApplicationNumber { get; set; }
        public string CompanyName { get; set; }
        public long InvoiceId { get; set; }
        public DateTime RequestedDate { get; set; }
        public string RequestedRemarks { get; set; }
        public int PaymentHeadId { get; set; }  
        public string PaymentHead { get; set; }
        public string RequestedRemarksDetails { get; set; }
        public string RequestedFilePath { get; set; }
        public string CRCRemarks { get; set; }
        public long CRCUserId { get; set; }
        public string CRCUserEmail { get; set; }
        public string CRCUserUserName { get; set; }
        public DateTime CRCProcessDate { get; set; } 
    }
}
