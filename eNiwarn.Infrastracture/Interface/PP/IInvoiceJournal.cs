using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.PP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Interface.PP
{
    public interface IInvoiceJournal
    {
        public Task<(IEnumerable<Domain.Entities.PP.InvoiceJournal>, int, string)> GetInvoiceJournalByAppCode(long ApplicationCode); 

        Task<(IEnumerable<Domain.Entities.PP.InvoiceJournal>, int, string)> Get_PP_ApplicationCode(int UserID);

        Task<(ApplicationBasicDetails, int, string)> GetApplicationBasicDetails(long ApplicationCode);

        Task<(int, string)> add_invoiceLog(long ApplicationCode, int stateCode, string receiptID, string errorMassage, string bodymsg);
    }
}
