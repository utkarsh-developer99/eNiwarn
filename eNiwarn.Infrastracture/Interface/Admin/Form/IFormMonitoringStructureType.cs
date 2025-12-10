using eNiwarn.Domain.Entities.Common.SelfCompliance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Interface.Admin.Form
{
    public interface IFormMonitoringStructureType
    {
        Task<(List<M_MonitoringStructureType>, int, string)> GetMonitoringStructureType(long MonitoringStructureTypeID);
        Task<(int, string)> UpsertM_MonitoringStructureType(M_MonitoringStructureType entityupdate);
    }
}
