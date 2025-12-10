using eNiwarn.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Interface.Admin.Form
{
    public interface IApplicationFinalSubmission_onError
    {
		Task<(List<ApplicationFinalSubmission_onError>, int, string)> GetSubMissionOnError(string Mode, string OfficeID, DateTime? FromDate, DateTime? ToDate, string ApplicationCode);
    }
}
