using eNiwarn.Domain.Entities.PP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Interface.PP
{
    public interface IApplicationChargeCalculation
    {
        Task<(ApplicationChargeCalculation, int, string)> RateCalculate(long appCode);
        Task<(ApplicationInvoiceMaster, int, string)> ApplicationPaymentBeforeFinalSubmission(ApplicationInvoiceMaster entity);
        Task<(ApplicationInvoiceMaster, int, string)> GetApplicationChargePayment(ApplicationInvoiceMaster entity);
        Task<(IEnumerable<ChargeCalculation>, int, string)> sp_IN_ApplicationChargeDetail(long ApplicationCode, string Query,string ReceiptId);
        public Task<(IEnumerable<ChargeCalculation>, int, string, string)> SP_IsPaymentDone_Update(ApplicationInvoiceMaster entity);
        public Task<(IEnumerable<ChargeCalculation>, int, string, string)> SP_IsPaymentDone_UpdateForDemo(ApplicationInvoiceMaster entity);
        Task<(IEnumerable<ChargeCalculation>, int, string, IEnumerable<ApplicationInvoiceAdjustAmount>)> sp_IN_ApplicationChargeDetail_ForPayment(long ApplicationCode, string Query, string ReceiptId,long InvoiceId);
    }
}
