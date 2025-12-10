using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Interface.Grievance
{
    public interface IGrievanceAction
    {
        #region Action History List
        //Task<(List<Domain.Entities.Grievance.GrievanceAction>, int, string)> GetMovementHistroty(string GrievanceRefNumber);
        Task<(List<Domain.Entities.Grievance.GrievanceAction>, int, string)> GetListForToUserID(long ToUserID,
            Domain.Entities.Common.EnumComman.GrievanceAction enm_GrievanceAction = Domain.Entities.Common.EnumComman.GrievanceAction.NotDefined);
        Task<(List<Domain.Entities.Grievance.GrievanceAction>, int, string)> GetPendingList(int ToUserID);
        Task<(List<Domain.Entities.Grievance.GrievanceAction>, int, string)> GetActionTakenList(int ToUserID);

        Task<(List<Domain.Entities.Grievance.GrievanceAction>, int, string)> GetTrack(string GrievanceRefNumber);
        Task<(List<Domain.Entities.Grievance.GrievanceActionStatus>, int, string)> GetAllActionStatus(eNiwarn.Domain.Entities.Common.EnumComman.FlagYesNo enm_GrievanceStatus = eNiwarn.Domain.Entities.Common.EnumComman.FlagYesNo.NotDefined);
        Task<(List<Domain.Entities.Grievance.GrievanceAction>, int, string)> GetGrievanceQueryList(int intUserID);

        Task<(List<Domain.Entities.Grievance.GrievanceAction>, int, string)> GetResponseReceivedList(int intUserID);
        #endregion

        #region Populate
        Task<(Domain.Entities.Grievance.GrievanceAction, int, string)> GetResponseDetails(string GrievanceRefNumber, int ActionID);
        Task<(Domain.Entities.Grievance.GrievanceAction, int, string)> GetClosedGrievance(string GrievanceRefNumber);
        #endregion

        Task<(int, string)> Submit(Domain.Entities.Grievance.GrievanceAction obj_GrievanceActionHistory, string strQuery);
        Task<(int QueriesResponseReceived, int QueriesResponseNotReceived, int QueriesResponseSend, int QueriesResponseNotSend)> GetQueryDashboardAsync(int officerUserId);
        Task<int> GetPendingCount(int officerUserId);


        

    }
}
