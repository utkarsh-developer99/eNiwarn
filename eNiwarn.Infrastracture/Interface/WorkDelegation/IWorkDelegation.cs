using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Interface.WorkDelegation
{
    public interface IWorkDelegation
    {
        Task<(List<Domain.Entities.Internal.WorkDelegation.WorkDelegation>, int, string)> GetWorkDelegation(long UserId);
        Task<(int, string)> UpsertWorkDelegation(Domain.Entities.Internal.WorkDelegation.WorkDelegation objWD);
        Task<(List<Domain.Entities.Internal.WorkDelegation.WorkDelegation>, int, string)> GetWorkDelegationByUserId(long UserId);
        Task<(Domain.Entities.Internal.WorkDelegation.WorkDelegation, int, string)> GetWorkDelegationById(long DelegationId);


    }
}
