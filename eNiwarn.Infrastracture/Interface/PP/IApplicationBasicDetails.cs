using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Domain.Entities.User;
using eNiwarn.Domain.Entities.Internal.UsersAndRole;
using eNiwarn.Infrastructure.Data.DataAccess.GenericRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Dapper.SqlMapper;

namespace eNiwarn.Infrastructure.Interface.PP
{
    public interface IApplicationBasicDetails : IGenericRepository<ApplicationBasicDetails>
    {
        Task<(ApplicationBasicDetails, int, string)> InsertAsyncs(ApplicationBasicDetails appCode);
        Task<(ApplicationBasicDetails, int, string)> UpdateAsyncs(ApplicationBasicDetails appCode);
        Task<(IEnumerable<ApplicationBasicDetails>, int, string)> GetAllListByUserID(long userID);
        Task<(IEnumerable<ApplicationBasicDetails>, int, string)> GetAllPendingpaymentList(long userID);
        Task<FormLinkActionClassProp> GetFormLinkActiveClass(long AppCode);
        Task<(ApplicationBasicDetails, int, string)> GetApplicationBasicDetails(long appCode, long userCode);
        Task<(ApplicationBasicDetails, int, string)> GetExemptionDetails(long appCode, long userCode);

        Task<(IEnumerable<ApplicationBasicDetails>, int, string)> I_sp_Pp_ApplicationBasicDetailsForm(long userID, string Query);
        Task<ApplicationBasicDetails> PaymentReceiptsDetails(long ApplicationCode, string ReceiptId);
        Task<(ApplicationCount, int, string)> Get_External_Application_Count(long userID);
        Task<(int, string)> DeleteApplicationByApplicationCode(long userID, long ApplicationCode);
        Task<(List<string>, string)> GetExemptionRemrks_ByAppCode(long ApplicationCode);
        Task<(int, string)> SP_PP_UPDATE_ApplicationStatus(long userID, long ApplicationCode);
        Task<(IEnumerable<TypeOfAbstractionStructure>, int, string)> GetAllTypeOfAbstractionStructure(long ApplicationCode);

        Task<(int, string)> sp_IN_ApplicationProposedGWStructure(List<TypeOfAbstractionStructureUpSert> typeOfAbstractionStructure);

        Task<(IEnumerable<Comman_HeaderDetail>, int, string)> GetMinistryDetails();

        Task<(int, string)> DeleteAttachmentFile(long ApplicationCode, string AttachmentTypeCode);
        Task<(int, string)> SP_PP_DeleteNBC(long ApplicationCode);
        Task<ApplicationBasicDetails> PaymentReceiptsDetailsRenew(long ApplicationCode, string ReceiptId);
        Task<(int, string)> UpsertApplicationOnRenewal(ApplicationBasicDetails entity);
        Task<(int, string)> CheckConditionOnRenew(long AppCode);
        Task<(int, string)> CheckConditionOnRevival(long ApplicationCode);
        Task<(IList<dynamic>, int, string)> SP_InvoicePaymentDetails(int UserId);
        Task<(IEnumerable<ApplicationBasicDetails>, int, string)> GetApplicationNumberListByUserID(long userID);
        Task<(int, string)> CheckNocapNocNumberForIntegratedType(string OldNocNumber, int AppTypeCode, int IntegratedTypeId, int WaterQualityCode);
        Task<(int, string)> UpsertAdditionalAttachment(Domain.Entities.PP.AdditionalAttachments ObjADoc);
        Task<(List<Domain.Entities.PP.AdditionalAttachments>, int, string)> GetAdditionalAttachment(long ApplicationCode);
        Task<(IEnumerable<AddDocumentCategory>, int, string)> GetDocumentCategory(string Query);
        Task<(List<Domain.Entities.PP.AdditionalAttachments>, int, string)> DeleteAdditionalAttachment(long AddAttachId);
        Task<(List<Users_Internal>, int, string)> GetTransferApplication(long ApplicationCode,string Query);
        Task<(ApplicationBasicDetails, int, string)> PopulateApplicationBasicDetails(long appCode);
    }
}
