using eNiwarn.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.PP
{
    public class ApplicationInvoiceOnlinePaymentDetails : CommonDateByOn
    {
        public long ApplicationCode { get; set; }
        public long InvoiceId { get; set; }
        public string XMLData { get; set; }  //c
        public int NoOfTransaction { get; set; }
        public DateTime TransactionDate { get; set; }
        public long FilePath { get; set; }
        public string TransactionRefId { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreateDate { get; set; }

    }
}
