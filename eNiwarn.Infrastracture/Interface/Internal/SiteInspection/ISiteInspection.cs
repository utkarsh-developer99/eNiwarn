using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.Internal;
using eNiwarn.Domain.Entities.PP;
using System;
using eNiwarn.Infrastructure.Interface.Internal.SiteInspection;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Interface.Internal.SiteInspection
{
    public interface ISiteInspection
    {
        Task<(SiteInspection_PZDetails, int, string)> SiteInspection_PZDetailsAttachment(SiteInspection_PZDetails siteInspection_PZ);
        Task<(IList<SiteInspection_PZDetails>, int, string)> GetSiteInspection_PZDetailsAttachmentlist(long AppCode);
        Task<(int, string)> DeleteAttachmentFile(long ApplicationCode, string AttachmentTypeCode);

        Task<( int, string)> SiteInspectionRechareStructureDetailsAttachment(SiteInspection_RechargeInsideAndOutsideDetails siteInspection_Recharge);
        Task<(IList<SiteInspection_RechargeInsideAndOutsideDetails>, int, string)> GetSiteInspectionRechareStructureDetailsAttachmentlist(long AppCode, long siteInspectionID);

        Task<(int, string)> DeleteRechareStructureDetailsAttachmentFile(long applicationCode, string attachmentRechareStructureID);

        Task<(dynamic, int, string)> GetListConditionAsPerNOC(long AppCode);        
        Task<(SiteInspectionDetail, int, string)> AddConditionAsPerNOCData(SiteInspectionDetail siteInspection);
        Task<(SiteInspectionDetail, int, string)> GetByAppCodeSiteInspection_Details(long AppCode);
        Task<(int, string)> UpdateConditionAsPerNOCData(SiteInspectionDetail siteInspection);

        Task<(int, int, string)> submit_SiteInspectionfinal(SiteInspectionDetail siteInspectionDetail);

        Task<(IList<SiteinspecAvailableRebateDetails>, int, string)> GetListNOCForSiteInspection(long  userID ,string typeForAction);
        Task<(SiteinspecAvailableRebateDetails, int, string)> GetByAppCodeNOCForSiteInspection(long appCode);

        Task<(int, string)> submitForRebateSiteInspection(SiteinspecAvailableRebateDetails siteinspecAvailableRebate);

        Task<(int, string)> RejectSiteInspectionByEO(long userID, int ActionId, long ApplicationCode,string EO_Remarks);

        Task<(IList<SiteinspecAvailableRebateDetails>, int, string)> GetListNOCForSiteInspectionCompleted(long userID, string typeForAction, string QueryType);
        Task<(IList<SiteinspecAvailableRebateDetails>, int, string)> SearchListNOCForSiteInspection(long UserId, string ActionType,DateTime FromDate, DateTime ToDate, long ApplicationCode, string QueryType);
        Task<(IList<SiteInspectionDetail>, int, string)> FinalViewSubmit(long AppCode, bool IsSubmit, int ActionId, string QueryType,string eo_Remarks);

    }
}
