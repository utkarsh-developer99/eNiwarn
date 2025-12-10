using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.Common.SelfCompliance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Interface.Admin.Form
{
    public interface IFormMonitoringType
    {
        Task<(List<M_MonitoringType>, int, string)> GetMonitoringType(long MonitoringTypeID);
        Task<(int, string)> UpsertM_MonitoringType(M_MonitoringType entityupdate);
    }
}
