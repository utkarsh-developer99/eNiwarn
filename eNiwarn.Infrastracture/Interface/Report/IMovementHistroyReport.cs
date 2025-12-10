using eNiwarn.Domain.Entities.PP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Interface.Report
{
    public interface IMovementHistroyReport
    {
        public Task<(IEnumerable<Domain.Entities.Internal.ApplicationMovementHistory>, int, string)> Sp_MovementHistoryReport(string Mode, DateTime FromDate, DateTime ToDate, string ApplicationCode);

        public Task<(IEnumerable<Domain.Entities.Internal.ApplicationMovementHistory>, int, string)> Sp_Rpt_MovementHistoryView(string Mode, DateTime FromDate, DateTime ToDate, string ApplicationCode);

		public Task<(IEnumerable<Domain.Entities.PP.ApplicationBasicDetails>, int, string)> Sp_CompleteMovementHistoryReport(string Mode, long ApplicationCode);
		public Task<(IEnumerable<Domain.Entities.PP.ApplicationBasicDetails>, int, string)> Sp_CompleteApplicationHistoryReport(string Mode);

    }
}
