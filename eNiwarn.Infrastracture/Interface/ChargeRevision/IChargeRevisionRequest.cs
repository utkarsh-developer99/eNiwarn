using eNiwarn.Domain.Entities.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Interface.ChargeRevision
{
    public interface IChargeRevisionRequest
    {
        public Task<(int, string)> UpsertChargeRevision(Domain.Entities.ChargeRevision.ChargeRevisionRequest objData,string Query);
        public Task<(int, string, long)> CheckOnPPChargeRevisionRequest(long ApplicationCode, long InvoiceId,string Query);
        public Task<(List<Domain.Entities.ChargeRevision.ChargeRevisionRequest>, int, string)> GetRequestedList(long UserId);
        public Task<(List<Domain.Entities.ChargeRevision.ChargeRevisionRequest>, int, string)> GetListByAssignedUser(long UserId);
        public Task<(Domain.Entities.ChargeRevision.ChargeRevisionRequest, int, string)> GetChargeRevisionRequestById(long ChargeRevisionId);
        public Task<(List<Domain.Entities.ChargeRevision.ChargeRevisionRequest>, int, string)> ChargeRevisionReportByAppTypeCode(long ApplicationTypeCode, int OfficeID,string Query);
        public Task<(IEnumerable<Domain.Entities.ChargeRevision.ChargeRevisionRequest>, int, string)> GetChargeRevisionRequests();
        public Task<(List<Domain.Entities.ChargeRevision.ChargeRevisionRequest>, int, string)> ChargeRevisionReport();
        public Task<(List<Domain.Entities.ChargeRevision.ChargeRevisionRequest>, int, string)> GetCRCListForSchedule(long UserId);
        public Task<(int, string)> UpsertCRCSchedule(Domain.Entities.ChargeRevision.CRCSchedule objSchedule, string Query);
        public Task<(List<Domain.Entities.ChargeRevision.ChargeRevisionForReport>, int, string)> GetChargeRevisionForReport(string JsonData, string Query);
        public Task<(Domain.Entities.ChargeRevision.CRCSchedule, int, string)> GetCRCScheduleByChargeRevisionId(long ChargeRevisionId);
        public Task<(int, string)> CancelMeeting(long UserId, long ChargeRevisionId, string ReasonForCancel);
        public Task<(int, string)> UpsertCommitteeDecision(Domain.Entities.ChargeRevision.CRCCommitteeDecision objData, string Query);
        public Task<(Domain.Entities.ChargeRevision.CRCCommitteeDecision, int, string)> GetCommitteeDecisionByChargeRevisionId(long ChargeRevisionId);

   }
}
