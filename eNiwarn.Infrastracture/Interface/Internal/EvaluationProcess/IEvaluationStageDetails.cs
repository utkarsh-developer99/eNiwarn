
using eNiwarn.Domain.Entities.Company;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using eNiwarn.Domain.Entities.PP;
using eNiwarn.Domain.Entities.Internal.UsersAndRole;
using eNiwarn.Infrastructure.Data.DataAccess.GenericRepository;
using eNiwarn.Domain.Entities.Common;
using eNiwarn.Infrastructure.Data.DataAccess.Internal.EvaluationProcess;
using eNiwarn.Domain.Entities.Internal.EvaluationProcess;
using eNiwarn.Domain.Entities.Internal;
using eNiwarn.Domain.Entities.Internal.EAC;

namespace eNiwarn.Infrastructure.Interface.Internal.EvaluationProcess
{
    public interface IEvaluationStageDetails
    {
        Task<(IEnumerable<ApplicationBasicDetails>, int, string)> sp_IN_ApplicationBasicDetailsForm(Int32 UserId, Int32 RoleId, Int32 ActionId, string Query); 

        public Task<(FinalSubmissionViewModel, int, string, string)> sp_IN_ApplicationFinalSubmissionDetailForm(long ApplicationCode, Int32 UserId, Int32 RoleId);
        public Task<(ApplicationBasicDetails, int, string)> SP_IN_EvaluationStageDetail(ApplicationBasicDetails ObjEvaluationStageDetail);
        public Task<(IN_EvaluationOfficerActionDetails, int, string)> SP_IN_EvaluationOfficerActionDetails(IN_EvaluationOfficerActionDetails ObjEvaluationStageDetail);
        public Task<(List<IN_EvaluationOfficerActionDetails>, int, string)> SP_IN_EvaluationOfficerActionDetails(long ApplicationCode, Int32 UserId, Int32 RoleId);
        public Task<(ApplicationMovementHistory, int, string)> SP_IN_ApplicationMovementHistory1(long ApplicationCode, Int32 UserId, Int32 RoleId);
        public Task<(ApplicationBasicDetails, int, string)> SP_IN_ApplicationMovementHistory(ApplicationBasicDetails ObjEvaluationStageDetail, Int32 InternalUser_Id, string SystemIp);

        public Task<(ApplicationBasicDetails, int, string)> SP_IN_RaiseQuery(ApplicationBasicDetails ObjEvaluationStageDetail);
        //public Task<ApplicationBasicDetails> SP_IN_FrowardedfromEvaluationStage(ApplicationBasicDetails ObjEvaluationStageDetail);
        public Task<(CountApplicationMovementHistory, int, string)> SP_IN_Get_Count_Application_MovementHistory(Int32 UserId, Int32 RoleId, string Query);
        public Task<(EAC_Details, int, string)> SP_IN_EAC_Initialize(long ApplicationCode, Int32 InternalUser_Id, Int32 ActionId, Int32 CreatedBy);

        public Task<(Holidays, int, string)> sp_Submit(long ApplicationCode, DateTime datePikById, string TimeslotList, string EmailID, string WebexLink);
        // public Task<IEnumerable<Holidays>> sp_EACTimeSlot();
        public Task<(EAC_Details, int, string)> sp_SubmitEACDecision(long ApplicationCode, String ObservationEAC, String Revisedreport, Int64 CreatedBy);

        public Task<(Attachments, int, string)> sp_EvaluationAttachment(Attachments attachments);
        Task<(IEnumerable<InternalDashBoardCount>, int, string)> SP_IN_Get_InternalDashBoardData(int UserId, int RoleId, long ApplicationCode, int StateCode, String Query);
        public Task<(EvaluationStageDetail, int, string)> SP_IN_ValidateApplication_EvaluationStage(long ApplicationCode, int UserId, int RoleId);
        public Task<(int, string)> CheckApplicationExistsInEAC(long ApplicationCode);
        public Task<(int, string)> CheckRestrictionEO_ForceEACProcess(long ApplicationCode);
        public Task<(int, string)> CheckDoubleTaxationIsApplicable(long ApplicationCode);

    }
}
