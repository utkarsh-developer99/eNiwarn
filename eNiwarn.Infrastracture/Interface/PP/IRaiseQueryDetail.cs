using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.Internal;
using eNiwarn.Domain.Entities.Internal.EvaluationProcess;
using eNiwarn.Domain.Entities.PP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Interface.PP
{
    public interface IRaiseQueryDetail
    {
        //Task<List<RaiseQueryDetail>> SP_IN_RaisedQueryResponse(long userID); 
        //public Task<IEnumerable<EO_AttachmentRemarks>> Get_IN_ApplicationFinalSubmissionDetailForm(long ApplicationCode); 
        //public Task<IEnumerable<RaiseQueryDetail>> GetAllAsyncByAppCode(long ApplicationCode);
        //public Task<IEnumerable<RaiseQueryDetail>> sp_Pp_ApplicationsAttachmentForm(Attachments entity); 
        //public Task<IEnumerable<Holidays>> HolidayDetails();
        //Task<RaiseQueryDetail> SP_Ex_RaisedQueryResponse(long ApplicationCode,string Remarks);


        public Task<(List<RaiseQueryDetail>, int, string)> SP_IN_RaisedQueryResponse(long userID);
        public Task<(IEnumerable<EO_AttachmentRemarks>, int, string, int)> SP_IN_RaisedQueryResponse1(long ApplicationCode, string ApplicationNumber);
        public Task<(IEnumerable<RaiseQueryDetail>, int, string)> SP_RaiseQueryApplicationdetail(long ApplicationCode);
        public Task<(IEnumerable<RaiseQueryDetail>, int, string)> sp_Pp_ApplicationsAttachmentForm1(long ApplicationCode, string ApplicationNumber);
        public Task<( int, string)> sp_Pp_ApplicationsAttachmentForm(Attachments entity);
        public Task<(IEnumerable<Holidays>, int, string)> HolidayDetails();
        public Task<(RaiseQueryDetail, int, string)> SP_Ex_RaisedQueryResponse(long ApplicationCode, string Remarks, Int64 CreatedBy);
       
        public Task<(int, int,int)> Schedule_EAC_For_PP_COUNT(int UserID);
        //public async Task<(int, string)> sp_Pp_ApplicationsAttachmentForm(Attachments entity)
        //public Task UpdateAsyncRemarksAttachmentID(Attachments entityToUpdate);
        Task<(List<Domain.Entities.Common.SelfCompliance.RaiseQuerySelfInspection>, int, string)> GetRaiseQuerySelfInspection(long ApplicationCode, int UserID);
        Task<(IEnumerable<ApplicationBasicDetails>, int, string)> RaiseQueryAtPPList(long userID);
    }
}
