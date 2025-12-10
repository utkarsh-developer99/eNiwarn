using eNiwarn.Domain.Entities.PP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Interface.User
{
    public interface IUserNWS
    {
        public Task<ApplicationBasicDetails> GetGet_UserNsws(string InvestorSwsId, string InvestorReqId, string ApprovalId);
        public Task<(ApplicationBasicDetails, int, string)> GetUserNsws(string InvestorSwsId, string InvestorReqId, string ApprovalId, string ProjectId);
        public Task<UserNswsM> updateUserNswsDetails(string InvestorSwsId, string InvestorReqId, string ProjectId, string ApprovalId, long ApplicationCode);

        Task<IEnumerable<UserNswsM>> GetAllUserNswsData(string InvestorSwsId, string InvestorReqId, string ApprovalId, string ProjectId);
    }
}
