using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Interface.Grievance
{
    public interface IGrievanceQuery
    {
        Task<(List<Domain.Entities.Grievance.GrievanceQueryViewModel>, int, string)> GetGrievanceQueryList(int intUserID,string GrievRefNumber="",string strQuery="");
        Task<(int QueriesResponseReceived, int QueriesResponseNotReceived, int QueriesResponseSend, int QueriesResponseNotSend)> GetQueryDashboardAsync(int officerUserId);
    }
}
