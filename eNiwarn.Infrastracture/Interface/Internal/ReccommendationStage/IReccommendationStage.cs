using eNiwarn.Domain.Entities.Internal.EvaluationProcess;
using eNiwarn.Domain.Entities.Internal;
using eNiwarn.Domain.Entities.PP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Interface.Internal.ReccommendationStage
{
    public interface IReccommendationStage
    {
        Task<IEnumerable<ApplicationBasicDetails>> I_sp_IN_ApplicationBasicDetailsForm(Int32 UserId, Int32 RoleId, Int32 ActionId);


        public Task<FinalSubmissionViewModel> I_sp_IN_ApplicationFinalSubmissionDetailForm(long ApplicationCode, Int32 UserId, Int32 RoleId);

        public Task<ApplicationBasicDetails> I_SP_IN_ApplicationMovementHistory(ApplicationBasicDetails ObjEvaluationStageDetail, Int32 InternalUser_Id);
         
        public Task<IN_EvaluationOfficerActionDetails> I_SP_IN_EvaluationOfficerActionDetails(IN_EvaluationOfficerActionDetails ObjEvaluationStageDetail);

        
        //public Task<ApplicationBasicDetails> I_sp_Pp_ApplicationBasicDetailsForm(Int64 ApplicationCode, Int64 UserId);

        public Task<(ApplicationBasicDetails, int, string)> I_sp_Pp_ApplicationBasicDetailsForm(long ApplicationCode, long UserId);

        public Task<(Attachments, int, string)> sp_ReccommendationStageAttachment(Attachments attachments);

        public Task<(RecommendedQuantumKLD, int, string)> I_sp_RecommendedQuantumKLD(long ApplicationCode, long UserId);
        public Task<(List<RecommendedQuantumKLD>, int, string)> I_sp_RecommendedQuantumKLDList(long UserId );

        public Task<(int, string)> I_sp_RecommendedQuantumKLDPost(RecommendedQuantumKLD recommendedQuantumKLD);

        public Task<(List<RecommendedQuantumKLD>, int, string)> I_sp_RecommendedChangeQuantumListReport(long ApplicationCode);
        public Task<(string, int, string)> FormEvaluvationDetails(long ApplicationCode);
        public Task<(List<RecommendedQuantumKLD>, int, string)> I_sp_RecommendedQuantumKLDOutbox(long UserId, string ActionType, int AppTypeCode);
    }
}
