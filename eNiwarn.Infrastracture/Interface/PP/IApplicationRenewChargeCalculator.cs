using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.Common.SelfCompliance;
using eNiwarn.Domain.Entities.PP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Dapper.SqlMapper;

namespace eNiwarn.Infrastructure.Interface.PP
{
	public interface IApplicationRenewChargeCalculator
	{
        public Task<(IEnumerable<RenewChargeCalculator>, int, string)> GetExcessQuantumWithdrawal(RenewChargeCalculator entity);
        public Task<(IEnumerable<RenewChargeCalculator>, IEnumerable<PFMS_HeadWiseFinalPayment>, int, string)> GetRenewChargeCalculation(Domain.Entities.PP.RenewChargeCalculator entity);
    }
}
