using eNiwarn.Domain.Entities.Internal;
using eNiwarn.Domain.Entities.Internal.Report;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Interface.Report
{
    public interface INOCAPPendingCharge
    {
        Task<(List<NOCAPPendingCharge>, int, string)> SP_RPT_IN_PENDINGCHARGE_Count(int ApplicationPurposeCode, string firstDay, string lastDay, int officeid, int ApplicationTypeCode);

        Task<(List<OrgDashBoardAllData>, int, string)> SP_IN_PendingCharge_AllData(int ApplicationTypeCode, int actionId, string firstDay, string lastDay, int officeId);
    }
}
