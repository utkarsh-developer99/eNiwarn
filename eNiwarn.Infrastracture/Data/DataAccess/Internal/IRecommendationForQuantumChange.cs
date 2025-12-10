using eNiwarn.Domain.Entities.Internal;
using eNiwarn.Domain.Entities.PP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Data.DataAccess.Internal
{
    public interface IRecommendationForQuantumChange
    {
        public Task<(List<RecommendedQuantumKLD>, int, string)> I_sp_RecommendedChangeQuantumListReport(long ApplicationCode);
        public Task<(ApplicationBasicDetails, int, string)> I_SP_IN_ApplicationMovementHistory(long ApplicationCode, long InternalUser_Id, string SystemIp);
        public Task<(int, string)> I_sp_RecommendedQuantumKLDPost(long ApplicationCode,string Remarks,int ActionByHOD,long UserId);
    }
}
