using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Internal
{
    public class ApplicationInvoiceAdjustAmount
    {
        public String ApplicationInvoiceAdjustAmountId {  get; set; }
        public long RefApplicationCode {  get; set; }
        public String RefNocNumber {  get; set; }
        public long RefInvoiceId {  get; set; }
        public int PaymentHeadCode {  get; set; }
        public decimal AdjustableAmount {  get; set; }
        public long AdjustBy {  get; set; }
		[DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
		public DateTime AdjustOn {  get; set; }
        public String AdjustSystemIP {  get; set; }
        public bool IsCurrentUse {  get; set; }
        public long NewApplicationCode {  get; set; }
        public long NewInvoiceId {  get; set; }
        public decimal  PaidAmount {  get; set; }
        public decimal PendingAmount {  get; set; }
        public long PaymentBy {  get; set; }
		
		public DateTime PaymentDate {  get; set; }
        public String PaymentSystemIP {  get; set; }
        public String PaymentHead {  get; set; }
        public string? AdjustmentStatus { get; set;}
    }
}
