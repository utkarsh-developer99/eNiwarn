using eNiwarn.Domain.Entities.Internal.EvaluationProcess;
using eNiwarn.Domain.Entities.PP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Interface.Internal.RaiseQuery
{
    public interface IRaiseQuery
    {
        public Task<(ApplicationBasicDetails, int, string)> sp_IN_ApplicationFinalSubmissionDetailForm(long ApplicationCode, Int32 UserId, Int32 RoleId);
        Task<IEnumerable<ApplicationBasicDetails>> sp_IN_ApplicationBasicDetailsForm(Int32 UserId, Int32 RoleId, Int32 ActionId);
        public Task<ApplicationBasicDetails> SP_IN_RaiseQuery(ApplicationBasicDetails ObjEvaluationStageDetail);
        public Task<ApplicationBasicDetails> SP_IN_ApplicationMovementHistory(ApplicationBasicDetails ObjEvaluationStageDetail, Int32 InternalUser_Id, string SystemIp);
        public Task<ApplicationBasicDetails> SP_IN_EvaluationStageDetail(ApplicationBasicDetails ObjEvaluationStageDetail);
        public Task<IN_EvaluationOfficerActionDetails> SP_IN_EvaluationOfficerActionDetails(IN_EvaluationOfficerActionDetails ObjEvaluationStageDetail);
        public Task<FinalSubmissionViewModel> sp_IN_ApplicationFinalSubmissionDetailFormForRaiseQuery(long ApplicationCode, int UserId, int RoleId);
        public Task<(List<Domain.Entities.Report.RaiseQueryReport>, int, string)> GetRaiseQueryReportByAppCode(long ApplicationCode);
    }
}
