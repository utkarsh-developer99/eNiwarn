using eNiwarn.Domain.Entities.Admin.Form;
using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.Company;
using eNiwarn.Domain.Entities.Internal;
using eNiwarn.Domain.Entities.Payment;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Infrastructure.Data.DataAccess.GenericRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Interface.Admin.Form
{
    public interface IFormApplicationBasicDetails : IGenericRepository<Ad_ApplicationBasicDetails>
    {
        Task<bool> MyCustomRepositoryMethodExampleAsync();
        Task<(IEnumerable<ApplicationBasicDetails>, int, string)> GetAllApplicationListForDelete();
		Task<(IEnumerable<ApplicationBasicDetails>, int, string)> GetAllApplicationListForUpdateGeology();
		Task<(int, string)> UpdateGeology(Int64 applicationCode, int Geology);
        Task<(IEnumerable<PendancyReport>, int, string)> Rpt_GetOrgDashBoard_office_State_DistrictWise(int OfficeId, int StateCode, int DistrictCode, int ApplicationTypeCode, string Query);
        Task<(IEnumerable<PendancyReport>, int, string)> Sp_Get_office_State_DistrictWiseDetails(string FromDate, string ToDate, int OfficeId, int ApplicationTypeCode, int ApplicationStatus, int DistrictCode, int StateCode, string Query);
        Task<(IEnumerable<PendancyReport>, int, string)> PendingReportDetails(string FromDate, string ToDate, int OfficeId, int ApplicationTypeCode, int ApplicationStatus, int DistrictCode, int UserID, int StateCode, string Query);
        Task<(IEnumerable<PendancyReport>, int, string)> GetOfficerDetailsByOffice(string FromDate, string ToDate, int OfficeId, int ApplicationTypeCode, int ApplicationStatus, int DistrictCode, int StateCode, string Query,int RoleID);
        Task<(List<UserHelpDesk>, int, string)> IssueMovementHistory(int To_UserId, string Query);
        Task<(DateDetailsForInvoice, int, string)> ApplicationDetailsBYAppCode(Int64 ApplicationCode);
        Task<IEnumerable<ApplicationBasicDetails>> EAC_Modification_Log(Int64 ApplicationCode,string Query);
        Task<string> GetApplicationWorkflow(long applicationCode);


    }
}
