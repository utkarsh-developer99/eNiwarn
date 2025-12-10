using eNiwarn.Infrastructure.Interface.PP;
using eNiwarn.Infrastructure.Interface.Report;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Data.DataAccess.Report
{
    public class ReportOfWork : IReportOfWork
    {
        public ReportOfWork(IMovementHistroyReport _movementHistroyReport)
        {
            movemetHistroyReport = _movementHistroyReport;
        }
        public IMovementHistroyReport movemetHistroyReport { get; }
    }
}
