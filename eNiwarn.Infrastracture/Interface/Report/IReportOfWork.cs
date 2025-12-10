using eNiwarn.Infrastructure.Interface.PP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Interface.Report
{
    public interface IReportOfWork
    {
        IMovementHistroyReport movemetHistroyReport { get; }
    }
      
}
