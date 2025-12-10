using eNiwarn.Domain.Entities.Company;
using eNiwarn.Domain.Entities.PP;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Interface.Admin.Form
{
    public interface IInvoiceGenerate_Automatic
    {
        public Task<(ApplicationBasicDetails, int, string)> InvoiceGenerate_Automatic(long ApplicationCode, long InvoiceId);
        public Task<(List<ApplicationBasicDetails>, int, string, string)> SP_Invoice_GenerateNocapVerification_Auto(long ApplicationCode, long InvoiceId, string Query);
        public Task<(ApplicationBasicDetails, int, string, string)> GenerateInvoice_PendingCharge(long ApplicationCode, long InvoiceId, string Query);
        public Task<CompanyProfile> GetUserByIDCompanyList(long UserID);
        public Task<(List<ApplicationBasicDetails>, int, string, string)> InvoiceReceipt_Automatic(long ApplicationCode, long InvoiceId, string Query);
        public Task<(ApplicationBasicDetails, int, string, string)> InvoiceReceipt_Generate(long ApplicationCode, long InvoiceId,int ReceiptSrNo, string Query,string MerchantBatchCode);
      public Task<(List<ApplicationBasicDetails>, int, string)> GetPendingNOCForGenerate();
        public Task<(ApplicationBasicDetails, int, string)> I_sp_Pp_ApplicationBasicDetailsForm_GenrateNOC(Int64 ApplicationCode, Int64 UserId);
    }
}
