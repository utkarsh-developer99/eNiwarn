using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.Common.SelfCompliance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Interface.Admin.Form
{
    public interface IFormRenewal_Quantum_Conditions
    {
        Task<(List<Renewal_Quantum_Conditions>, int, string)> GetRenewalQuantamCondition(long RenewalQuantumConditionId);
        Task<(int, string)> UpsertRenewalQuantamCondition(Renewal_Quantum_Conditions entityupdate);
    }
}
