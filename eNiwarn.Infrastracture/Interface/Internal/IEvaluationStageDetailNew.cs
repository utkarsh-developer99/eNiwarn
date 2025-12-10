using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.Common.SelfCompliance;
using eNiwarn.Domain.Entities.Internal;
using eNiwarn.Domain.Entities.Internal.EAC;
using eNiwarn.Domain.Entities.Internal.EvaluationProcess;
using eNiwarn.Domain.Entities.Internal.UsersAndRole;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Domain.Entities.PP.SelfCompliance;
using eNiwarn.Domain.Entities.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Interface.Internal
{
    public interface IEvaluationStageDetailNew
    {
        public Task<(List<ApplicationBasicDetails>, int, string)> SP_IN_Internal_EO_RE_APP_GridDetail(long ApplicationCode, Int32 UserId, Int32 RoleId, int ActionId, string Query);
        public Task<(EvaluationStageDetail, int, string)> SP_IN_ValidateApplication_EvaluationStage(long ApplicationCode, string Query, int UserId, int RoleId);
        /// Sub
        Task<(ApplicationBasicDetails, int, string, string)> sp_IN_ApplicationFinalSubmissionDetailForm(long ApplicationCode, int UserId, int RoleId);
        public Task<(EvaluationStageDetail, int, string)> Get_IN_GetEvaluationStageDetailByAppCode(long ApplicationCode, int UserId, int RoleId);
        public Task<(M_EvaluationStageValidate, int, string)> SP_M_GetEvaluationStageDetailValidate(long ApplicationCode, int UserId, int RoleId);
        public Task<(IN_EvaluationOfficerActionDetails, int, string)> SP_IN_EvaluationOfficerActionDetails(IN_EvaluationOfficerActionDetails entity);
        public Task<(List<IN_EvaluationOfficerActionDetails>, int, string)> SP_IN_EvaluationOfficerActionDetails(long ApplicationCode, int UserId, int RoleId);


        public Task<(ApplicationMovementHistory, int, string)> SP_IN_ApplicationMovementHistory1(long ApplicationCode, Int32 UserId, Int32 RoleId);
        public Task<(ApplicationBasicDetails, int, string)> SP_IN_ApplicationMovementHistory(ApplicationBasicDetails ObjEvaluationStageDetail, Int32 InternalUser_Id,string SystemIp);

        public Task<(IEnumerable<ApplicationInvoiceDetail>, int, string)> sp_IN_ApplicationChargeDetail(long ApplicationCode, string Query);
        public Task<(IEnumerable<Users_Internal>, int, string, string)> SP_IN_GetUserAssignDetailFromEO(long ApplicationCode, string Query, int InternalActionStatus, int Geology);
        public Task<(EvaluationStageDetail, int, string)> SP_IN_EvaluationStageDetail(long ApplicationCode, int UserId, int RoleId);
        public Task<(ApplicationBasicDetails, int, string)> SP_IN_EvaluationStageDetail(ApplicationBasicDetails entity);
        public Task<(ApplicationBasicDetails, int, string)> SP_IN_RaiseQuery(ApplicationBasicDetails ObjEvaluationStageDetail);
        public Task<(EAC_Details, int, string)> SP_IN_EAC_Initialize(long ApplicationCode, int InternalUser_Id, int ActionId, int CreatedBy, int EAC_Count);
        public Task<(int, string)> SP_IN_UpdateNocValidaty(DateTime NOC_ValidUpto, Int32 UserId, long ApplicationCode);
        public Task<(ApplicationBasicDetails, int, string)> SP_IN_GetEMailAndSMSData(long id);
        public Task<(IEnumerable<StagewiseActions>, int, string)> GetActionStatus(long ApplicationCode, string Query);
        public Task<(List<ApplicationBasicDetails>, int, string)> SP_IN_FILTER_RECORD(Int32 UserId, string Query);
        public Task<(List<DoubleTaxation>, int, string)> Get_M_DoubleTaxation(Int64 ApplicationCode, string Query);
        public Task<(int, string)> SP_IN_Create_Partial_Payment_For_DoubleTaxation(long ApplicationCode, int DoubleTaxationStatus, int UserId, string SystemIP, bool IsFinalPaymentSubmit, string Query);

        public Task<(List<RaiseQuerySelfInspection>, int, string)> SP_M_SelfInspectionHead(long ApplicationCode, int SelfInspectionHeadId, string Name, string ActionName, string ControllerName, string Description, bool isActive, string Query);
        public Task<(int, string)> SP_IN_Create_Partial_Payment_For_ImposeNonCompliancePenalty(Int64 ApplicationCode, string JsonDataForPenalty, long UserId, string SystemIP, string Query,bool IsImposeNCPenalty);

        Task<(List<Domain.Entities.Common.M_ApplicationCharge>, int, string, bool)> PenaltiesOnInspectionForRenew(long AppCode);
        public Task<(int, string)> sp_SelfInsp_ExcessQuantum_WD(Int64 ApplicationCode, List<ExcessQuantumWDByAppCode> listOfExcessQuantum, long UserId, string Query,bool IsImposeEQW);
        Task<(IEnumerable<InternalDashBoardCount>, int, string)> SP_IN_Get_SiteInspectionInternalDashBoardData(int UserId, int RoleId, long ApplicationCode, int StateCode, String Query);
        Task<(int, string, int, int, int, int)> NOCAP_Charge_Verification_Count_For_DashBoard(int UserId, String Query);
        Task<(int, string)> sp_EligibilityCheckGeology(long appCode, int geologyCode);
        Task<(int, string, int)> sp_RecommendedQuantumKLD(long appCode, decimal quantum_KLD, decimal quantum_KLY, decimal deWateringQuantum_KLD, decimal deWateringQuantum_KLY, decimal SwimmingPoolQuantum_KLD, decimal SwimmingPoolQuantum_KLY, string quantumChangeRemarks, long InternalUser_Id, string SpecialConditionforNOC, string Query);

        public Task<(int, string)> DeletePenalityIfNotImpose(Int64 ApplicationCode,string Query);

        //public Task<(IEnumerable<Users_Internal>, int, string, string,int, string)> SP_IN_GetUserAssignRecommendedChargeQuantumFromEO(long ApplicationCode,decimal QuantumKLD, int InternalActionStatus, int Geology);
        //public Task<(IEnumerable<Users_Internal>, int, string)> SP_IN_GetUserAssignHOD_NameForEO_RecommendedChangeQuantum(long ApplicationCode);
        public Task<(int, string)> EODoubleTaxation(long ApplicationCode, DateTime? DoubleTaxationEOFromDate, DateTime? DoubleTaxationEOToDate,decimal? OtherCGWATotalAmount_EO, int DoubleTaxationStatus, string Query);
        public Task<(IList<dynamic>, int, string)> GetCheckPendingPaymentDetails(string Query);   
         public Task<(int, string)> UpdateEoVerifiedStructures(long ApplicationCode, EOVerifiedStructures objData);
        Task<(eNiwarn.Domain.Entities.Internal.EOVerifiedStructures, int, string)> GetEoVerifiedStructures(long ApplicationCode);  
        Task<(int, string,int)> UpdateEoGeology(long ApplicationCode, int GeologyId, long UserId);
        Task<(int, string)> UpdateEoRemarksForAttachment(long AttachmentID, long ApplicationCode, string EoRemarks, bool EoAcceptOrRaise);
        Task<(int, string)> UpsertSelfInspectionEoRemarks(ApplicationBasicDetails entity);
        Task<(List<SelfInspectionHead>, int, string)> GetSelfInspectionEoRemarks(long AppCode);
        Task<(List<Domain.Entities.Common.M_ApplicationCharge>, int, string)> GetSystemPenaltyByAppCode(long AppCode);


    }
}
