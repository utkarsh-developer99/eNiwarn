using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.PP
{
    public class InvoiceJournal
    {
        public long InvoiceId { get; set; }
        public int UserID { get; set; }
        public long ApplicationCode { get; set; }

        public string ApplicationNumber { get; set; }
        public DateTime TransactionDate { get; set; }

        public int ReceiptNo { get; set; }

        public decimal DebitAmount { get; set; }

        public decimal CreditAmount { get; set; }

        public decimal Balance { get; set; }

        public int StateCode { get; set; }
    }
}
