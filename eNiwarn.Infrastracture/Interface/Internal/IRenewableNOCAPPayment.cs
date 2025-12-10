
using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.Internal;
using eNiwarn.Domain.Entities.Payment;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Domain.Entities.PP.Renew;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Interface.Internal
{
    public interface IRenewableNOCAPPayment
    {
        Task<(IEnumerable<NoCapRenewDetail>, int, string)> GetAllNoCapRenewList(Int64 UserId, string UserType);
        Task<(int, string)> UpdatePaymentDetails(long AppCode, decimal TotalChargeAmount, decimal TotalPaymentAmount, int UserId, string SystemIP);
        Task<(int, string)> InsertPaymentHead(List<InternalPaymentHead> orders, int UserId, long ApplicationCode, decimal TotalPaymentCharge, string SystemIP, bool isSelfComplinesVerified, int ApplicationTypeCode, int AppSubTypeCode, bool IsDrinkingDomesticUse, bool isSubmitted, string remark, string eo_remark, int WaterQualityCode,bool IsDoubleTaxationApplicableVerify);
        //Task<(int, string)> InsertPaymentHeadDateLessThen(int UserId, long ApplicationCode, decimal TotalPaymentCharge, string SystemIP, bool isSelfComplinesVerified, int ApplicationTypeCode, int AppSubTypeCode, bool IsDrinkingDomesticUse, bool isSubmitted, string remark, string eo_remark, int WaterQualityCode);
        Task<(List<InternalPaymentHead>, dynamic, int, string, NocapAllData, RenewNocapForApplication, bool isSubmitted)> Get_NOCAP_PendingChargeDetails(long AppCode, long UserId, string Query);
        ///
        Task<(List<NOCAP_Charge_Verification>, int, string)> GetAllPendingChargeVerificationForApproval(long UserId, string Action, string UserType);
        Task<(List<NOCAP_Charge_Verification>, int, string)> GetAllPendingChargeVerificationForCompletedApproved(long UserId, string Action, string UserType);
        Task<(NOCAP_Charge_Verification, int, string, NocapAllData, RenewNocapForApplication)> GetPendingChargeVerificationForApprovalByAppCode(long ApplicationCode, long UserId, string Query);
        Task<(int, string, long)> UPSERTPendingChargeVerificationForApproval(NOCAP_Charge_Verification ObjData, string SystemIP, string Querys);
        Task<(dynamic, IList<NOCAP_Charge_Details>, int, string, string)> NOCAPPendingChargeForApprovalReport(long ApplicationCode);

        Task<(ApplicationBasicDetails, int, string, string)> sp_IN_ApplicationFinalSubmissionDetailForm(long ApplicationCode, int UserId, int RoleId);
        Task<(int, string, decimal, List<NocapPendingChargeVerificationDetails>)> SP_IN_CalculateNOCAPPendingCharges(NocapPendingChargeVerificationDetails objdata);
        Task<(IEnumerable<NoCapRenewDetail>, int, string)> GetAllNoCapRenewCompletedList(Int64 UserId, string UserType);
        Task<(int, string, int)> UpdateNocapQuantumVerification(Domain.Entities.PP.ApplicationBasicDetails obj, bool IsVerified);
        Task<(List<NOCAP_Charge_Details>, int, string, PendingChargeVerification)> GetNOCAP_Charge_DetailssByAppCode(long ApplicationCode);
        Task<(int, string, int)> OfficeChangeForQuantunKLD(long AppCode, decimal TotalQuantumKLD, int CreateBy); 
        Task<(List<NOCAPChangeHistoryForOfficeChange>, int, string)> GetAllNOCAPChangeHistoryForOfficeChangeList(long AppCode);
        Task<(IEnumerable<NOCAP_Charge_Verification>, int, string,long)> PullBackAction(long AppCode, string Query, string PullBackRemarks,string SystemIP,Int64 UserId,bool IsFinalPaymentSubmit);

		Task<(IEnumerable<NOCAP_Charge_Verification>, int, string)> GetAllNOCAPChargeVerification(long AppCode, string Nocnumber);
        public Task<(int, int, string)> UploadMasterFile(Attachments attachment);
        Task<(List<NOCAP_Charge_Verification>, int, string)> GetAllPendingChargeVerificationForRejected(long UserId, string Action, string UserType);
        Task<(ApplicationBasicDetails, int, string, string)> sp_IN_ApplicationBasicDetailWithNOCAP_Rejected(long ApplicationCode, int UserId, int RoleId);
        Task<(List<NOCAP_Charge_Verification>, int, string)> GetAllPendingChargeVerificationForApproved(long UserId, string Action, string UserType);
        Task<(List<NOCAP_Charge_Verification>, int, string)> GetAllPullBackNCV(long UserId, string Query);
        Task<(List<NOCAP_Charge_Details>, int, string)> NOCVCalculateCharge(string ChargeId, string Query);
    }
}
