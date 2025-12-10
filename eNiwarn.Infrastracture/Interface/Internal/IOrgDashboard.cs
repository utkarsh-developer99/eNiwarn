using eNiwarn.Domain.Entities.PP;
using eNiwarn.Domain.Entities.Internal;
using eNiwarn.Infrastructure.Data.DataAccess.GenericRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using eNiwarn.Domain.Entities.Common;

namespace eNiwarn.Infrastructure.Interface.Internal
{
    public interface IOrgDashboard
    {
        Task<(List<OrgDashBoardCount>, int, string)> SP_IN_Org_Dashboard_Count(int ApplicationPurposeCode, string firstDay, string lastDay, int? officeid, int? ApplicationTypeCode, int? StateCode, int? DistrictCode, int? BlockCode);
        Task<(List<OrgDashBoardAllData>, int, string)> SP_IN_Org_Dashboard_AllData(string FromDate, string ToDate, int? officeId, int? ApplicationTypeCode, int ApplicationStatus);
        Task<(List<OrgDashBoardAllData>, int, string)> SP_IN_Org_Dashboard_AllData1(string FromDate, string ToDate, int? officeId, int? ApplicationTypeCode, int ApplicationStatus, int ApplicationRebate);
        Task<(IEnumerable<Office>, int, string)> GetAllTypeOfOffice();
        Task<(IEnumerable<PendancyReport>, int, string)> GetPendencyReport();
        Task<(IEnumerable<PendancyReport>, int, string)> GetSiteInspectionReport(DateTime FromDate, DateTime ToDate);
        Task<(IEnumerable<PendancyReport>, int, string)> PeriodWiseSummary(string Status, int ApplicationType, string Quntum_KLD);
        Task<(IEnumerable<OrgDashBoardAllData>, int, string)> PeriodWiseDetails(int OfficeId, string Status, int ApplicationType, string Quntum_KLD, string WorkingDays);
        Task<(List<ApplicationBasicDetails>, int, string)> GetApplicationForAdmin(int ApplicationTypeId, string ApplicationNumber, DateTime FromDate, DateTime ToDate, string ProjectName, Int64 ApplicationCode);

        Task<(OrgDashBoardCount, int, string)> GetTotalCountForDashboardData(string Query);
        Task<(eNiwarn.Domain.Entities.Internal.DashBoardSearchData, int, string)> GetCountForDashboard(eNiwarn.Domain.Entities.Internal.DashBoardSearchData objData, string Query);
        Task<(List<eNiwarn.Domain.Entities.Internal.DashboardFilterData>, int, string)> GetDashboardFilerDetail(int OfficeId, DateTime FDate, DateTime TDate, int apptcode, string StausType, string Query);

    }
}

