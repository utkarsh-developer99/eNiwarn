using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.Internal.EvaluationProcess;
using eNiwarn.Infrastructure.Data.DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Interface
{
    public interface IMailLogRepository
    {
        #region SEND Email  
        Task<(int, string)> SP_UpsertMailLog(MailLogs objMLog);

        Task<(object, int, string)> SP_GetMailLog(string Action, string ApplicationCode, string FromDate, string ToDate);

        Task<(int, string)> SendEmail(MailLogs objLog);

        //Task<(int, string)> SendmailForCreateUser(string MailTo, string otp, EmailSettings emailSettings, int UserId);

        Task<(int, string)> SP_SaveEmailResponse(MailLogs objMLog);
        Task<(EmailAndSMSBodyContant, int, string)> CreateEmailFormatBy(EmailAndSMSBodyContant objEmailBodyContant, IN_EvaluationOfficerActionDetails userActionDetails);
        #endregion

        #region SEND SMS 
        Task<(int, string)> SP_UpsertSmsLog(SmsLogs objSL);
       
        Task<(EmailAndSMSBodyContant, int, string)> SendSms(EmailAndSMSBodyContant objSMSBodyContant);

        #endregion
    }
}
