using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.Internal;
using eNiwarn.Domain.Entities.Internal.EvaluationProcess;
using eNiwarn.Domain.Entities.PP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Interface.Internal.HOD_RD_Approval
{
    public interface IHOD_RD_Approval
    {
        public Task<FinalSubmissionViewModel> sp_IN_ApplicationFinalSubmissionDetailForm(long ApplicationCode, Int32 UserId, Int32 RoleId);
        //Task<IEnumerable<ApplicationBasicDetails>> sp_IN_ApplicationBasicDetailsForm(Int32 UserId, Int32 RoleId, Int32 ActionId);
        public Task<ApplicationBasicDetails> SP_IN_RaiseQuery(ApplicationBasicDetails ObjEvaluationStageDetail);
        public Task<(ApplicationBasicDetails, int, string)> SP_IN_ApplicationMovementHistory(ApplicationBasicDetails ObjEvaluationStageDetail, Int32 InternalUser_Id, string SystemIp);
        //public Task<ApplicationBasicDetails> SP_IN_EvaluationStageDetail(ApplicationBasicDetails ObjEvaluationStageDetail);
        public Task<IN_EvaluationOfficerActionDetails> SP_IN_EvaluationOfficerActionDetails(IN_EvaluationOfficerActionDetails ObjEvaluationStageDetail);
         
        public Task<(ApplicationBasicDetails, int, string)> I_sp_Pp_ApplicationBasicDetailsForm(Int64 ApplicationCode, Int64 UserId); 
        public Task<(ApplicationBasicDetails, int, string)> I_sp_Pp_ApplicationBasicDetailsForm_GenrateNOC(Int64 ApplicationCode, Int64 UserId);

        public Task<(Attachments, int, string)> sp_HODAttachment(Attachments attachments);

        Task<(IEnumerable<Comman_HeaderDetail>, int, string)> GetMinistryDetails();

        Task<(int, string)> Insert_Record_IN_NOC_Pdf_Detail(long ApplicationCode,string QrCodeURL,int NocType);
        public Task<(ApplicationBasicDetails, int, string)> sp_Pp_ApplicationBasicDetailsForm_GenrateNOC(Int64 ApplicationCode,string QrCodeUri, Int64 UserId);
    }
}
