using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.PP
{
    public class ApplicationInvoiceDetail
    {
        public long InvoiceDetailId { get; set; }
        public long InvoiceId { get; set; }
        public decimal ECRate { get; set; }
        public decimal DeterrentFactor { get; set; }
        public decimal AbstractionCharges { get; set; }
        public decimal EnvironmentalCompensation { get; set; }
        public decimal ProcessingFees { get; set; }
        public bool isActive { get; set; }
        public bool IsDeleted { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public long ModifiedBy { get; set; }
        public DateTime ModifiedOn { get; set; }
        public string InvoiceDetailTimeStamp { get; set; }
        public string ChargeDesc { get; set; }
        public string C2 { get; set; }
        public string C11 { get; set; }
        public decimal Amount { get; set; }

        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
    }
}
