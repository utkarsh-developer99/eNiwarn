
using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.Company;
using eNiwarn.Domain.Entities.Internal;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Domain.Entities.User;
using eNiwarn.Infrastructure.Data.DataAccess.GenericRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Interface.Admin.Form
{
    public interface IUserHelpDesk
    {

        Task<(List<UserHelpDesk>, int, string)> GetAllIssueDetailInternal(string Query, string UserID);
        Task<(IEnumerable<UserHelpDesk>, int, string, int, int, string, string)> IssueCreate(UserHelpDesk userHelpDesk, string ApplicationCode, string Query);
        Task<(int, string)> UpdateIssue(int Id, UserHelpDesk updatedIssue);
        Task<(UserHelpDesk, int, string)> GetFilePathsAndRemarks(int id);//ProcessByNIC
        Task<(IEnumerable<UserFeedback>, int, string)> GetAllFeedback(DateTime? FromDate, DateTime? ToDate);
        Task<(int, string)> UpdateAttachment(int detailid, string filePath);
        Task<(IEnumerable<Comman_Action>, int, string)> GetCommonAction(string Query);
        Task<(UserHelpDesk, int, string)> ViewIssueDetailsNIC(int Id, int To_UserId, string Query,int CategoryId);
        Task<(IEnumerable<IssuesApplication>, int, string)> GetIssueApplication(string Query, long UserId);
        Task<(int, string)> submitreplyToNIC(UserHelpDesk userHelpDesk, string Query);
        Task<(UserHelpDesk, int, string)> ViewIssueDetailsMovementHistory(int Id, int To_UserId, string Query);
        Task<ApplicationBasicDetails> GetHelpDetailsByApp(long id, string Query);



    }
}
