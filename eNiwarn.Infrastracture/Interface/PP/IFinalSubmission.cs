using eNiwarn.Domain.Entities.PP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Interface.PP
{
    public interface IFinalSubmission
    {
        Task<(FinalSubmissionViewModel, int, string)> GetAllListByApplicationCode(long AppCode, int userID);
        Task<(ApplicationBasicDetails, int, string, decimal, decimal)> FinalSubmit(long AppCode, long userID, string SystemIP);
        Task<(int, string)> SP_PP_ApplicationMovementHistoryValidate(long ApplicationCode);
        Task<(int, string)> sp_Pp_ApplicationFinalSubmission_For_Exemption(long ApplicationCode, long UserId);


        Task<(ECAndPenaltyRemoval, int, string)> GetECPenaltyRemoval(long ApplicationCode);
        Task<(int, string)> UpsertECPenaltyRemoval(ECAndPenaltyRemoval objData, string Query);
        Task<(List<ApplicationBasicDetails>, int, string)> GetECPenaltyByInternalUser(long userID);
        Task<(int, string)> IsApplicableForECPenaltyRemoveRequest(long ApplicationCode);
        Task<(int, string)> SP_PP_ApplicationMovementHistory_After_Zero_Payment(long AppCode,long InvoiceId);
        Task<(eNiwarn.Domain.Entities.Payment.DateDetailsForInvoice, int, string)> GetDateDetailsForInvoice(long ApplicationCode);
    }
}
