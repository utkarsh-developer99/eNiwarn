using eNiwarn.Domain.Entities.Payment;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Domain.Entities.PP.SelfCompliance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Interface.PP.SelfCompliance
{
    public interface ISelfInspection
    {
        Task<(List<eNiwarn.Domain.Entities.PP.ApplicationBasicDetails>, int, string)> GetListForInspection(int UserId);
        Task<(List<Domain.Entities.PP.SelfCompliance.SelfComplianceDetail>, int, string)> GetApplicationDetailForInspection(int userID, long AppCode);
        Task<(Domain.Entities.PP.SelfCompliance.SelfInspection, int, string)> GetSelfInspection(long AppCode);

        Task<(int, string,Guid)> UpsertSelfInspection(Domain.Entities.PP.SelfCompliance.SelfInspection objData);
        
        Task<(int, string)> UpsertSelfInspection_WellMonitor(Domain.Entities.PP.SelfCompliance.SelfInspection objData,string Query); 

        Task<(Domain.Entities.PP.SelfCompliance.SelfInspection, int, string)> GetSelfInspectionSummary(Guid SelfComplianceID, long AppCode);
        Task<(int, string)> CheckComplianceIsCompleted(long AppCode);
        Task<(List<ExcessQuantumWDByAppCode>, int, string)> GetExcessQuantumWDByAppCodeDetailForInspection(long AppCode);
        Task<(int, string)> ExcessQuantumDetailForSI(int userID, long AppCode, List<ExcessQuantumWDDetail> excessQuantumWDs,Guid? RaiseQuerySelfInspectionId, string RaiseQueryResponse);
        Task<(int, string)> DeleteExcessQuantumDetail(int userID, long AppCode);
        Task<(List<Domain.Entities.Common.M_ApplicationCharge>, int, string,bool)> PenaltiesOnInspectionForRenew(long AppCode);

        public Task<(ApplicationBasicDetails, int, string)> SP_IN_GetEMailAndSMSData(long id);
        Task<(List<NOCAP_Charge_Verification>, int, string)> ShowOnPPVerificationNOCForRejected(long UserId, string Action);
    }
}
