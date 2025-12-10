using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.Internal;
using eNiwarn.Domain.Entities.PP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Interface.Admin.Form
{
    public interface IPendingChargeVerification
    {
        Task<(List<PendingChargeVerification>, int, string)> GetPendingChargeVerification(string ApplicationCode,string FromDate, string ToDate,string Mode);
        Task<(IEnumerable<NoCapRenewDetail>, int, string)> GetAllNoCapRenewListOnEOSide(string Query);
        Task<(ApplicationBasicDetails, int, string, string)>NOCapRenewSubmissionDetailForm(long ApplicationCode);
        Task<(int, string)> InsertBlockcode(int UserID, long ApplicationCode, int BlockCode, int DistrictCode,string Query);
    }
}
