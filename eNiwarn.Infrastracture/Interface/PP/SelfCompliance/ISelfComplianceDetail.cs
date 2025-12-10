using eNiwarn.Domain.Entities.PP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Interface.PP.SelfCompliance
{
    public interface ISelfComplianceDetail
    {
        Task<(List<Domain.Entities.PP.SelfCompliance.SelfComplianceDetail>, int, string)> GetSelfComplianceDetail(int userID,long AppCode);
        Task<(int, string)> UpsertSelfCompliance(eNiwarn.Domain.Entities.PP.SelfCompliance.SelfComplianceDetail objData);
        Task<(List<Domain.Entities.PP.SelfCompliance.WorkFlowMeterDetails>, int, string)> GetWorkFlowMeterDetails(Guid WFMID, long ACode, string Query);
        Task<(int, string)> UpsertWorkFlowMeterDetails(eNiwarn.Domain.Entities.PP.SelfCompliance.WorkFlowMeterDetails objData,string Query);

        Task<(List<Domain.Entities.PP.SelfCompliance.GWAbstractionStructDetail>, int, string)> GetSelfCompGWAbstractionStructDetail(Guid SCGWSID, long ACode, string Query);
        Task<(int, string)> UpsertSelfGWAbstractionStructDetail(eNiwarn.Domain.Entities.PP.SelfCompliance.GWAbstractionStructDetail objData,string Query);
        Task<(List<Domain.Entities.PP.SelfCompliance.TelemetryVendorDetail>, int, string)> GetTelemetryVendorDetails(long AppCode, string Query);
        Task<(int, string)> UpsertTelemetryDetails(eNiwarn.Domain.Entities.PP.SelfCompliance.TelemetryVendorDetail objData,string Query);
        Task<(Domain.Entities.PP.SelfCompliance.SelfComplianceDetailPart2, int, string)> GetSelfComplianceDetailPart2(long ACode, string Query);
        Task<(int, string)> UpsertSelfComplianceDetailPart2(Domain.Entities.PP.SelfCompliance.SelfComplianceDetailPart2 objData,string Query);
        Task<(Domain.Entities.PP.SelfCompliance.SelfComplianceDetailPart3, int, string)> GetSelfComplianceDetailPart3(long AppCode);
        Task<(int, string)> UpsertSelfComplianceDetailPart3(Domain.Entities.PP.SelfCompliance.SelfComplianceDetailPart3 objData);
        Task<(Domain.Entities.PP.SelfCompliance.SelfComplianceDetail, int, string)> GetSelfComplianceSummary(Guid SelfComplianceID, long ACode);

    }
}
