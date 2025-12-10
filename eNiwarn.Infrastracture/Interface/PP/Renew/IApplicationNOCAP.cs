using eNiwarn.Domain.Entities.Internal;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Domain.Entities.PP.Renew;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Interface.PP.Renew
{
    public interface IApplicationNOCAP
	{
		public Task<(RenewNocapForApplication, int, string)> FindNocapRenewByNOCNumber(string nocNumber);
		public Task<(NocapAllData, int, string)> GetNocapAllDataDetails(string nocNumber);
		public Task<(long,int, string)> PostNocapDataFormAppBasicDetails(RenewNocapForApplication nocapForApplication);
		public Task<(int, string)> EditPostNocapDataFormAppBasicDetails(RenewNocapForApplication nocapForApplication);
		public Task<(int,int, string)> RenewEditUploadMasterFile(UploadFile uploadFile);
		public Task<(int,int, string)> UploadMasterFile(UploadFile uploadFile);
        public Task<(int, string)> UploadMasterFileID(int fileId);
        public Task<(IEnumerable<NoCapRenewDetail>, int, string)> GetAllNoCapRenewList();
        public Task<(int, string)> SP_Pp_ApplicationInvoiceOnlinePaymentDetails(long AppCode, int UserId);
        public Task<(IList<dynamic>, int, string)> SP_Pp_ApplicationInvoicePaymentDetails(long AppCode, int UserId);
        public Task<(int, int, string)> GetPendingPaymentCount(string Query);
        public Task<(IList<dynamic>, int, string)> SP_Pp_ApplicationInvoicePaymentDetailsByAppCode(long AppCode, int UserId);

        
    }
}
