using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Common
{
    public class MailLogs
    {
        public string OTP { get; set; }
        public long Id { get; set; }
        public long UserId { get; set; }
        public long ApplicationCode { get; set; }
        public string MailType { get; set; }
        public string FromUser { get; set; }
        public string ToUser { get; set; }
        public string Subject { get; set; }
        public string TemplateBody { get; set; }
        public string MessageResponse { get; set; }
        public bool IsSuccess { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public bool IsRetry { get; set; }
        public DateTime RetryDate { get; set; }
        public string BCCMail { get; set; }
        public string GmailBCCMail { get; set; }
        public string CCMail { get; set; }
        public string GmailCCMail { get; set; }
    }
    public class EmailAndSMSBodyContant
    {
        public long ApplicationCode { get; set; }
        public string? EACNo { get; set; }
        public enumQueryEvent? QueryEvent { get; set; }
        public string? strQueryEvent { get; set; }
        public string? Name { get; set; }
        public long UserID { get; set; }
        public string? ApplicationNumber { get; set; }
        public string? ProjectName { get; set; }
        public string UserEmail { get; set; }
        public string MobileNo { get; set; }
        public string? MailCC { get; set; }
        public string? MailBCC { get; set; }
        public string? Subject { get; set; }
        public string? EmailBody { get; set; }
        public string? DltEntityId { get; set; }
        public string? DltTemplateId { get; set; }
        public string? Signature { get; set; }
        public string? SMSBody { get; set; }
        public string? EmailOTP { get; set; }
        public string? SMSOTP { get; set; }
        public string? Date { get; set; }
        public string? Time { get; set; }
        public string? Amount { get; set; }
        public string Online_OffLine { get; set; }
        public bool? IsMailSent { get; set; }
        public bool? IsSmsSent { get; set; }

        public string? UserName { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string? Password { get; set; }
        public string? invoiceId { get; set; }
		public string? IssueName { get; set; }  
		public string? IssueTicketId { get; set; }
        public string? EACTemplateBody { get; set; }
        public eNiwarn.Domain.Entities.ChargeRevision.CRCSchedule objCRCSchedule { get; set; }
        public EmailAndSMSBodyContant()
        {
            objCRCSchedule = new ChargeRevision.CRCSchedule();
        }

    }
    public enum enumQueryEvent
    {
        NewUserRegistrationOTP,
        OTPlogin,

        ApplicationSubmitted,
        ApplicationRejected,
        ApplicationQueryRaise,
        ApplicationtoEACbyEO,
        ApplicationtoRejectedbyEO,
        ApplicationtoForwardByEO,
        ApplicationApprovedAndRejectedEAC,
        ApplicationApprovedByAO,
        ApplicationReturnedFromHOD,
        NOCGenerated,
        PaymentSuccesful,
        PaymentFailed,
        PaymentPending,
        EACScheduled,
        EACReschdules,
        EACRejected,
        EACNotAttended,
        EACStatus,
        EACApprovedSubjectedToReviseReport,
        CancelEAC,
        EACRADReport,

        ApplicationReturnedFromChairman,
        ApplicationReturnedFromMember,
        ApplicationReturnedFromRecommendationStage,
        ApplicationReturnedFromRecommendationAndApprovalStage,
        ApplicationtoForwardByRecommendationAndApprovalStage,
        ApplicationForwardedForPendingChargesVerification,
        AssignToHODForPendingChargesVerification,
        ChargesApprovedByHODForPendingChargesVerification,

        NOCAPChargesVerificationRejected,

        RenewalApplicationSubmission,
        ApplicationForwardedToEO,
        RenewalPaymentSuccesful,
        RenewalPaymentFailed,
        RenewalPaymentPending,

        SiteInspectionApproved,
        SelfInspectionDone,
        WorkDelegation,
        QueryResponseByPP,

        FirstRaiseQueryAlert1,
        FirstRaiseQueryAlert2,
        FirstRaiseQueryAlert3,

        SecondRaiseQueryAlert1,
        SecondRaiseQueryAlert2,
        InvoiceGenerated,
        IssueHelpDesk,
        ChargeRevisionScheduleMeeting,


    }
}
