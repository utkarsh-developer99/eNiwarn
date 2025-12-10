using eNiwarn.Domain.Entities.PP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Interface.PP
{
    public interface IUploadFileMaster
    {
        public Task<(UploadFile, int, string)> sp_UploadFileMaster(UploadFile uploadFile);
        public Task<(UploadFile, int, string)> sp_GetUploadFileDetail(long ApplicationCode);
        public Task<(UploadFile, int, string)> sp_UploadInvoiceFileMaster(UploadFile uploadFile);
        public Task<(UploadFile, int, string)> sp_UploadGenerateInvoice(UploadFile uploadFile);
        public Task<(UploadFile, int, string)> sp_UploadReceiptFileMaster(UploadFile uploadFile);
    }
}
