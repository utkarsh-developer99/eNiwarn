using Dapper;
using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.Company;
using eNiwarn.Domain.Entities.Internal.EvaluationProcess;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Domain.Entities.User;
using eNiwarn.Infrastructure.Interface;
using eNiwarn.Infrastructure.Utility.ConnectionFactory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;
using static System.Net.WebRequestMethods;

namespace eNiwarn.Infrastructure.Data.DataAccess
{
    public class MailLogRepository : IMailLogRepository
    {
        private readonly IConfiguration _configuration;
        private readonly DapperApplicationContext _dapperApplicationContext;
        private readonly EmailSettings _emailSettings;
        private readonly SmsService _smsService;
        private readonly SmsApiSettings _smsApiSettings;
        // private readonly CheckSms _checkSms;

        public MailLogRepository(IConfiguration configuration, DapperApplicationContext dapperApplicationContext, IOptions<EmailSettings> emailSettings, IOptions<SmsApiSettings> smsApiSettings)
        {
            _configuration = configuration;
            _dapperApplicationContext = dapperApplicationContext;
            _emailSettings = emailSettings.Value;
            _smsApiSettings = smsApiSettings.Value;

        }


        public async Task<(int, string)> SP_UpsertMailLog(MailLogs objML)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@Id", objML.Id, DbType.Int64);
                    parameters.Add("@ApplicationCode", objML.ApplicationCode, DbType.Int64);
                    parameters.Add("@MailType", objML.MailType, DbType.String);
                    parameters.Add("@FromUser", objML.FromUser, DbType.String);
                    parameters.Add("@ToUser", objML.ToUser, DbType.String);
                    parameters.Add("@Subject", objML.Subject, DbType.String);
                    parameters.Add("@TemplateBody", objML.TemplateBody, DbType.String);
                    parameters.Add("@MessageResponse", objML.MessageResponse, DbType.String);
                    parameters.Add("@IsSuccess", objML.IsSuccess, DbType.Boolean);
                    parameters.Add("@CreatedBy", objML.CreatedBy, DbType.Int32);
                    parameters.Add("@IsRetry", objML.IsRetry, DbType.Boolean);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    await connection.QueryAsync("SP_UpsertMailLog", parameters, commandType: System.Data.CommandType.StoredProcedure);

                    ReturnValue = parameters.Get<int>("@OutputID");
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (0, ex.Message);
            }
        }

        public async Task<(object, int, string)> SP_GetMailLog(string Action, string ApplicationCode, string FromDate, string ToDate)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            List<eNiwarn.Domain.Entities.Common.MailLogs> dataList = new List<MailLogs>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@Action", Action, DbType.String);
                    parameters.Add("@ApplicationCode", ApplicationCode, DbType.String);
                    parameters.Add("@FromDate", FromDate, DbType.String);
                    parameters.Add("@ToDate", ToDate, DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var data = await connection.QueryAsync("SP_GetMailLog", parameters, commandType: CommandType.StoredProcedure);
                    if (!data.IsNullOrEmpty())
                    {

                        dataList = data.AsEnumerable()
                            .Select(row => new eNiwarn.Domain.Entities.Common.MailLogs
                            {
                                Id = row.Id,
                                ApplicationCode = row.ApplicationCode,
                                MailType = row.MailType,
                                FromUser = row.FromUser,
                                ToUser = row.ToUser,
                                Subject = row.Subject,
                                TemplateBody = row.TemplateBody,
                                MessageResponse = row.MessageResponse,
                                IsSuccess = row.IsSuccess,
                                CreatedBy = row.CreatedBy,
                                CreatedOn = row.CreatedOn,
                                IsRetry = row.IsRetry,
                                RetryDate = row.RetryDate
                            }).ToList();

                    }

                    ReturnValue = parameters.Get<int>("@OutputID");
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();

                    return (dataList, ReturnValue, ReturnMessage);
                }

            }
            catch (Exception ex)
            {
                return (dataList, 0, ex.Message);
            }
        }
        public async Task<(int, string)> SendEmail(MailLogs objLog)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            bool SendMailByGmail = Convert.ToBoolean(_configuration.GetSection("AppSettings:SendMailByGmail").Value);
            if (SendMailByGmail)
            {
                await SendEmailOnGmail(objLog);
                return (ReturnValue, ReturnMessage);
            }
            else
            {
                try
                {
                    string FROM_MAIL = _configuration.GetSection("EmailApiSettings:FromMail").Value;
                    string SMTP_HOST_IP = _configuration.GetSection("EmailApiSettings:SmtpHostIp").Value;
                    int SMTP_HOST_PORT = Convert.ToInt32(_configuration.GetSection("EmailApiSettings:SmtpHostPort").Value);
                    string NETWORK_USER_NAME = _configuration.GetSection("EmailApiSettings:NetworkUserName").Value;
                    string NETWORK_PASSWORD = _configuration.GetSection("EmailApiSettings:NetworkPassword").Value;

                    objLog.FromUser = FROM_MAIL;

                    MailMessage message = new MailMessage();
                    ServicePointManager.ServerCertificateValidationCallback += (s, ce, ca, p) => true;
                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;//| SecurityProtocolType.Tls| SecurityProtocolType.Tls11| SecurityProtocolType.Tls12;

                    SmtpClient smtp = new SmtpClient(SMTP_HOST_IP, SMTP_HOST_PORT);
                    message.From = new MailAddress(FROM_MAIL);
                    message.Subject = objLog.Subject;
                    message.To.Add(new MailAddress(objLog.ToUser));
                    message.IsBodyHtml = true;
                    message.BodyEncoding = Encoding.UTF8;
                    message.Body = objLog.TemplateBody;
                    smtp.UseDefaultCredentials = false;
                    smtp.EnableSsl = true;
                    smtp.Credentials = new NetworkCredential(NETWORK_USER_NAME, NETWORK_PASSWORD);
                    smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                    try
                    {

                        smtp.Send(message);
                        objLog.IsSuccess = true;
                        objLog.MessageResponse = "MAIL SEND SUCCESSFULLY";
                        var result = SP_UpsertMailLog(objLog);
                        ReturnValue = 1;
                        ReturnMessage = objLog.MessageResponse;
                        return (ReturnValue, ReturnMessage);

                    }
                    catch (SmtpException ex)
                    {
                        objLog.IsSuccess = false;
                        objLog.MessageResponse = "EXCEPTION : " + ex.StatusCode.ToString() + "- " + ex.Message.ToString();
                        var result = SP_UpsertMailLog(objLog);
                        ReturnValue = 0;
                        ReturnMessage = objLog.MessageResponse;
                        return (ReturnValue, ReturnMessage);
                    }
                }
                catch (Exception ex)
                {
                    objLog.IsSuccess = false;
                    objLog.MessageResponse = ex.Message.ToString();
                    var result = SP_UpsertMailLog(objLog);
                    ReturnValue = 0;
                    ReturnMessage = objLog.MessageResponse;
                    return (ReturnValue, ReturnMessage);
                }
            }

        }
        public async Task<(int, string)> SendEmailOnGmail(MailLogs objLog)
        {
            objLog.FromUser = "bhuneerapp@gmail.com";
            int ReturnValue = 0;
            string ReturnMessage = "";
            string isMailFireValue = _configuration.GetSection("AppSettings:IsMailFire").Value;
            if (objLog == null || string.IsNullOrEmpty(objLog.FromUser) || string.IsNullOrEmpty(objLog.Subject) || string.IsNullOrEmpty(objLog.TemplateBody))
            {
                return (0, "objLog or one of its required properties is null.");
            }

            if (string.IsNullOrEmpty(isMailFireValue))
            {
                return (0, "AppSettings:IsMailFire key is missing or null.");
            }
            bool IsMailFired = Convert.ToBoolean(isMailFireValue);
            //bool IsMailFired = Convert.ToBoolean(_configuration.GetSection("AppSettings:IsMailFire").Value);
            try
            {
                MailMessage mail = new MailMessage();
                mail.To.Add("kesarwaniakash22@gmail.com");
                mail.CC.Add("narendra.sw27@gmail.com");
                //if (objLog.GmailCCMail != null && objLog.GmailCCMail != "")
                //{
                //    string[] splitCC = objLog.GmailCCMail.Split(',');
                //    foreach (var mCC in splitCC)
                //    {
                //        mail.CC.Add(new MailAddress(mCC.Trim()));
                //    }
                //}
                //if (objLog.GmailBCCMail != null && objLog.GmailBCCMail != "")
                //{
                //    string[] split = objLog.GmailBCCMail.Split(',');
                //    foreach (var mitem in split)
                //    {
                //        mail.Bcc.Add(new MailAddress(mitem.Trim()));
                //    }
                //}
               // mail.To.Add(new MailAddress(objLog.ToUser.Trim()));
                //mail.To.Add(objLog.ToUser);
                //mail.CC.Add(objLog.CCMail);
                mail.From = new MailAddress(objLog.FromUser);
                mail.Subject = objLog.Subject + ". Forwarded BY :" + objLog.ToUser;
                string Body = objLog.TemplateBody;
                mail.Body = Body;
                mail.IsBodyHtml = true;
                SmtpClient smtp = new SmtpClient();
                smtp.Host = "smtp.gmail.com";
                smtp.Port = 587;
                smtp.UseDefaultCredentials = false;
                smtp.Credentials = new System.Net.NetworkCredential("bhuneerapp@gmail.com", "azby hawn phby iybb"); // Enter seders User name and password     
                smtp.EnableSsl = true;
                try
                {
                    if (IsMailFired)
                    {
                        smtp.Send(mail);
                        objLog.IsSuccess = true;
                        objLog.MessageResponse = "MAIL SEND SUCCESSFULLY";
                    }
                    else
                    {
                        objLog.IsSuccess = true;
                        objLog.MessageResponse = "MAIL WILL NOT SENT BY OFFLINE";
                    }

                    var result = SP_UpsertMailLog(objLog);
                    ReturnValue = 1;
                    ReturnMessage = objLog.MessageResponse;
                    return (ReturnValue, ReturnMessage);
                }
                catch (SmtpException ex)
                {
                    objLog.IsSuccess = false;
                    objLog.MessageResponse = "EXCEPTION : " + ex.StatusCode.ToString() + "- " + ex.Message.ToString();
                    var result = SP_UpsertMailLog(objLog);
                    ReturnValue = 0;
                    ReturnMessage = objLog.MessageResponse;
                    return (ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                objLog.IsSuccess = false;
                objLog.MessageResponse = ex.Message.ToString();
                var result = SP_UpsertMailLog(objLog);
                ReturnValue = 0;
                ReturnMessage = objLog.MessageResponse;
                return (ReturnValue, ReturnMessage);
            }

        }

        #region SEND EMAIL (ANKUR 12-06-2024) 

        public async Task<(int, string)> SP_SaveEmailResponse(MailLogs objML)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", objML.ApplicationCode, DbType.Int64);
                    parameters.Add("@UserId", objML.UserId, DbType.Int64);
                    parameters.Add("@OTP", objML.OTP, DbType.String);
                    parameters.Add("@MailType", objML.MailType, DbType.String);
                    parameters.Add("@FromUser", objML.FromUser, DbType.String);
                    parameters.Add("@ToUser", objML.ToUser, DbType.String);
                    parameters.Add("@Subject", objML.Subject, DbType.String);
                    parameters.Add("@TemplateBody", objML.TemplateBody, DbType.String);
                    parameters.Add("@MessageResponse", objML.MessageResponse, DbType.String);
                    parameters.Add("@IsSuccess", objML.IsSuccess, DbType.Boolean);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    await connection.QueryAsync("sp_SaveEmailResponse", parameters, commandType: System.Data.CommandType.StoredProcedure);

                    ReturnValue = parameters.Get<int>("@OutputID");
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (0, ex.Message);
            }
        }

        //public async Task<(int, string)> SendmailForCreateUser(string MailTo, string otp, EmailSettings emailSettings, int UserID)
        //{
        //    MailLogs mailLog = new MailLogs();
        //    int ReturnValue = 0;
        //    string ReturnMessage = "";

        //    try
        //    {
        //        MailMessage message = new MailMessage();
        //        ServicePointManager.ServerCertificateValidationCallback += (s, ce, ca, p) => true;
        //        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

        //        SmtpClient smtp = new SmtpClient(emailSettings.SmtpHostIp, emailSettings.SmtpHostPort);

        //        message.From = new MailAddress(emailSettings.FromMail);
        //        message.Subject = "Your One-Time Password (OTP) for Secure Access";
        //        message.To.Add(new MailAddress(MailTo.Trim()));
        //        message.IsBodyHtml = true;
        //        message.BodyEncoding = Encoding.UTF8;
        //        message.Body = $@"
        //                            <p>Dear User,</p>
        //                            <p>To enhance the security of your account, we have generated a One-Time Password (OTP) for you. Please use the following OTP to complete your verification process:</p>
        //                            <p><strong>Your OTP: {otp}</strong></p>
        //                            <p>For your security, please do not share this OTP with anyone.</p>
        //                            <p><strong>Steps to Use Your OTP:</strong></p>
        //                            <ol>
        //                                <li>Enter the OTP in the required field on our website/app.</li>
        //                                <li>Click on the 'Verify' button to complete the process.</li>
        //                            </ol>
        //                            <p>If you did not request this OTP, please ignore this email. Your account remains secure, and no changes have been made.</p>
        //                            <p>For any assistance, please contact our support team at (011)-23383561.</p>
        //                            <p>Best regards,</p>
        //                            <p>CGWA</p>
        //                         ";

        //        smtp.UseDefaultCredentials = false;
        //        smtp.EnableSsl = true;
        //        smtp.Credentials = new NetworkCredential(emailSettings.NetworkUserName, emailSettings.NetworkPassword);
        //        smtp.DeliveryMethod = SmtpDeliveryMethod.Network;

        //        // Fill in MailLogs object
        //        mailLog.UserId = UserID;
        //        mailLog.OTP = otp;
        //        mailLog.FromUser = emailSettings.FromMail;
        //        mailLog.ToUser = MailTo;
        //        mailLog.Subject = message.Subject;
        //        mailLog.TemplateBody = message.Body;
        //        try
        //        {
        //            await smtp.SendMailAsync(message);
        //            mailLog.IsSuccess = true;
        //            mailLog.MessageResponse = "Mail Sent Successfully";
        //            ReturnValue = 1;
        //            ReturnMessage = mailLog.MessageResponse;
        //        }
        //        catch (SmtpException ex)
        //        {
        //            mailLog.IsSuccess = false;
        //            mailLog.MessageResponse = $"SEND MAIL FAILURE: {ex.Message} StatusCode: {ex.StatusCode} {ex.InnerException?.ToString()}";
        //            ReturnValue = 0;
        //            ReturnMessage = mailLog.MessageResponse;
        //        }

        //        // Save MailLogs regardless of success or failure
        //        var logResult = await SP_SaveEmailResponse(mailLog);
        //        // Return the result based on the email sending attempt
        //        return (ReturnValue, ReturnMessage);
        //    }
        //    catch (Exception ex)
        //    {
        //        // Handle any unexpected exceptions
        //        mailLog.IsSuccess = false;
        //        mailLog.MessageResponse = $"EXCEPTION: {ex.Message}";
        //        var logResult = await SP_SaveEmailResponse(mailLog);
        //        return (0, mailLog.MessageResponse);
        //    }
        //}

        public async Task<(EmailAndSMSBodyContant, int, string)> CreateEmailFormatBy(EmailAndSMSBodyContant objEmailBodyContant, IN_EvaluationOfficerActionDetails userActionDetails)
        {

            try
            {
                bool IsSMSFired = Convert.ToBoolean(_configuration.GetSection("AppSettings:IsSMSFire").Value);
                string HyperLink = "https://cgwa-bhuneer.mowr.gov.in/";
                if (IsSMSFired)
                {
                    switch (objEmailBodyContant.QueryEvent)
                    {
                        case enumQueryEvent.NewUserRegistrationOTP:
                            objEmailBodyContant.Subject = "Your Application One-Time Password (OTP) for Secure Access";
                            objEmailBodyContant.EmailBody = $@"
                                     <p>Dear User,</p>
                                    <p>To enhance the security of your account, we have generated a One-Time Password (OTP) for you. Please use the following OTP to complete your verification process:</p>
                                    <p><strong>Your OTP: {objEmailBodyContant.EmailOTP}</strong></p>
                                    <p>For your security, please do not share this OTP with anyone.</p>
                                    <p><strong>Steps to Use Your OTP:</strong></p>
                                    <ol>
                                        <li>Enter the OTP in the required field on our website/app.</li>
                                        <li>Click on the 'Verify' button to complete the process.</li>
                                    </ol>
                                    <p>If you did not request this OTP, please ignore this email. Your account remains secure, and no changes have been made.</p>
                                    <p>For any assistance, please contact our support team at (011)-23383561.</p>
                                    <p>Best regards,</p>
                                    <p>CGWA</p>
                                  
                                 ";

                            break;
                        case enumQueryEvent.ApplicationSubmitted:
                            objEmailBodyContant.Subject = "Application submitted successfully";
                            objEmailBodyContant.EmailBody = $@"
                                    <p>Dear {objEmailBodyContant.Name},</p>
                                    <p>Application submitted successfully. Application details are :</p>
                                    <p><strong>Application Number : {objEmailBodyContant.ApplicationNumber}</strong></p>
                                    <p><strong>Name of the project : {objEmailBodyContant.ProjectName}</strong></p>
                                    <p>Please note application number for future reference. For regular updates of the application, please login to {HyperLink}</p>
                                    <p><strong>This is an auto-generated email.  Do not reply to this email.</strong></p>
                                    <p>Regards,</p>
                                    <p> CGWA Team</p>
                                 ";
                            break;
                        case enumQueryEvent.QueryResponseByPP:
                            objEmailBodyContant.Subject = "Application Query Response Submitted Successfully";
                            objEmailBodyContant.EmailBody = $@"
                                    <p>Dear {objEmailBodyContant.Name} / {objEmailBodyContant.UserID},</p>
                                    <p>The <strong>Application Number : {objEmailBodyContant.ApplicationNumber}, (M/s {objEmailBodyContant.ProjectName})</strong> query response submitted Successfully </p>
                                    <p>For details, please login {HyperLink}</p>
                                    <p><strong>This is an auto-generated email.  Do not reply to this email.</strong></p>
                                    <p>Regards,</p>
                                    <p>CGWA Team</p>
                                 ";
                            break;
                        case enumQueryEvent.ApplicationRejected:
                            objEmailBodyContant.Subject = "Application REJECTED";
                            objEmailBodyContant.EmailBody = $@"
                                    <p>Dear {objEmailBodyContant.Name},</p>
                                    <p>The <strong>Application Number : {objEmailBodyContant.ApplicationNumber}, ({objEmailBodyContant.ProjectName})</strong> is REJECTED. </p>
                                    <p>For details, please login {HyperLink}</p>
                                    <p><strong>This is an auto-generated email.  Do not reply to this email.</strong></p>
                                    <p>Regards,</p>
                                    <p> CGWA Team</p>
                                 ";
                            break;
                        case enumQueryEvent.ApplicationQueryRaise:
                            objEmailBodyContant.Subject = "Query raised on application";
                            objEmailBodyContant.EmailBody = $@"
                                    <p>Dear {objEmailBodyContant.Name},</p>
                                    <p>Query has been raised for the <strong>Application Number : {objEmailBodyContant.ApplicationNumber}, ({objEmailBodyContant.ProjectName})</strong>. </p>
                                    <p>For details, please login {HyperLink}</p>
                                    <p><strong>This is an auto-generated email.  Do not reply to this email.</strong></p>
                                    <p>Regards,</p>
                                    <p> CGWA Team</p>
                                 ";
                            break;
                        case enumQueryEvent.ApplicationtoEACbyEO:
                            objEmailBodyContant.Subject = "Application forwarded to " + userActionDetails.ForwardUserName + "";
                            objEmailBodyContant.EmailBody = $@"
                                    <p>Dear {objEmailBodyContant.Name} / {objEmailBodyContant.UserID},</p>
                                    <p>The <strong>Application Number : {objEmailBodyContant.ApplicationNumber}, (M/s {objEmailBodyContant.ProjectName})</strong> is successfully forwarded from {userActionDetails.FromUser} to {userActionDetails.ForwardUserName}. </p>
                                    <p>For details, please login {HyperLink}</p>
                                    <p><strong>This is an auto-generated email.  Do not reply to this email.</strong></p>
                                    <p>Regards,</p>
                                    <p> CGWA Team</p>
                                 ";
                            break;

                        case enumQueryEvent.ApplicationtoForwardByEO:
                            objEmailBodyContant.Subject = "Application forwarded to " + userActionDetails.ForwardUserName + "";
                            objEmailBodyContant.EmailBody = $@"
                                    <p>Dear {objEmailBodyContant.Name} / {objEmailBodyContant.UserID},</p>
                                    <p>The <strong>Application Number : {objEmailBodyContant.ApplicationNumber}, M/s ({objEmailBodyContant.ProjectName})</strong> is successfully forwarded from {userActionDetails.FromUser} to  {userActionDetails.ForwardUserName} </p>
                                    <p>For details, please login {HyperLink}</p>
                                    <p><strong>This is an auto-generated email.  Do not reply to this email.</strong></p>
                                    <p>Regards,</p>
                                    <p> CGWA Team</p>
                                 ";
                            break;

                        case enumQueryEvent.ApplicationtoRejectedbyEO:
                            objEmailBodyContant.Subject = "Application recommendation for rejection from " + userActionDetails.FromUser + "";
                            objEmailBodyContant.EmailBody = $@"
                                    <p>Dear {objEmailBodyContant.Name},</p>
                                    <p><strong>Application Number : {objEmailBodyContant.ApplicationNumber}, (M/s {objEmailBodyContant.ProjectName})</strong> is successfully recommendation  rejected From {userActionDetails.FromUser}. </p>
                                    <p>For details, please login {HyperLink}</p>
                                    <p><strong>This is an auto-generated email.  Do not reply to this email.</strong></p>
                                    <p>Regards,</p>
                                    <p> CGWA Team</p>
                                 ";
                            break;



                        case enumQueryEvent.ApplicationApprovedAndRejectedEAC:
                            objEmailBodyContant.Subject = "Application Approved in EAC";
                            objEmailBodyContant.EmailBody = $@"
                                    <p>Dear {objEmailBodyContant.Name},</p>
                                    <p><strong>Application Number : {objEmailBodyContant.ApplicationNumber}, (M/s {objEmailBodyContant.ProjectName})</strong> is approved in Expert Appraisal Committee (EAC). </p>
                                    <p>For details, please login {HyperLink}</p>
                                    <p><strong>This is an auto-generated email.  Do not reply to this email.</strong></p>
                                    <p>Regards,</p>
                                    <p> CGWA Team</p>
                                 ";
                            break;
                        case enumQueryEvent.ApplicationApprovedByAO:
                            objEmailBodyContant.Subject = "Application is successfully Approved";
                            objEmailBodyContant.EmailBody = $@"
                                    <p>Dear {objEmailBodyContant.Name},</p>
                                    <p><strong>Application Number : {objEmailBodyContant.ApplicationNumber}, (M/s {objEmailBodyContant.ProjectName})</strong> is successfully Approved.
                                    </p>
                                    <p>For details, please login {HyperLink}</p>
                                    <p><strong>This is an auto-generated email.  Do not reply to this email.</strong></p>
                                    <p>Regards,</p>
                                    <p> CGWA Team</p>
                                 ";
                            break;
                        case enumQueryEvent.NOCGenerated:
                            objEmailBodyContant.Subject = "NOC Generated";
                            objEmailBodyContant.EmailBody = $@"
                                    <p>Dear {objEmailBodyContant.Name},</p>
                                    <p>No Objection Certificate for the <strong>Application Number : {objEmailBodyContant.ApplicationNumber}, (M/s {objEmailBodyContant.ProjectName})</strong> is generated. </p>
                                    <p>NOC may be downloaded through login in {HyperLink}</p>
                                    <p><strong>This is an auto-generated email.  Do not reply to this email.</strong></p>
                                    <p>Regards,</p>
                                    <p> CGWA Team</p>
                                 ";
                            break;
                        case enumQueryEvent.PaymentSuccesful:
                            objEmailBodyContant.Subject = "Payment Succesfull";
                            objEmailBodyContant.EmailBody = $@"
                                    <p>Dear {objEmailBodyContant.Name},</p>
                                    <p>The payment of  <strong> Rs. {objEmailBodyContant.Amount} for Application Number : {objEmailBodyContant.ApplicationNumber}, (M/s {objEmailBodyContant.ProjectName})</strong> has been
                                        successfully made. Thank you for your transaction. </p>
                                    <p>For details, please login {HyperLink}</p>
                                    <p><strong>This is an auto-generated email.  Do not reply to this email.</strong></p>
                                    <p>Regards,</p>
                                    <p> CGWA Team</p>
                                 ";
                            break;
                        case enumQueryEvent.PaymentFailed:
                            objEmailBodyContant.Subject = "Payment Failed";
                            objEmailBodyContant.EmailBody = $@"
                                    <p>Dear {objEmailBodyContant.Name}/{objEmailBodyContant.UserID},</p>
                                   
                                    <p>The payment for <strong>Application Number : {objEmailBodyContant.ApplicationNumber}, (M/s {objEmailBodyContant.ProjectName})</strong> is FAILED. Please try again after <font color='red'>24 
                                        hours</font> .</p>
                                    <p>For details, please login {HyperLink}</p>
                                    <p><strong>This is an auto-generated email.  Do not reply to this email.</strong></p>
                                    <p>Regards,</p>
                                    <p> CGWA Team</p>
                                 ";
                            break;
                        case enumQueryEvent.PaymentPending:
                            objEmailBodyContant.Subject = "Payment Pending";
                            objEmailBodyContant.EmailBody = $@"
                                    <p>Dear {objEmailBodyContant.Name},</p>
                                    <p>The payment for <strong>Application Number : {objEmailBodyContant.ApplicationNumber}, (M/s {objEmailBodyContant.ProjectName})</strong> is PENDING. Please check after some time.
                                    <p>For details, please login {HyperLink}</p>
                                    <p><strong>This is an auto-generated email.  Do not reply to this email.</strong></p>
                                    <p>Regards,</p>
                                    <p> CGWA Team</p>
                                 ";
                            break;

                        case enumQueryEvent.EACScheduled:
                            string TBody = "";
                            if (objEmailBodyContant.EACTemplateBody != "" && objEmailBodyContant.EACTemplateBody != null)
                            {
                                TBody = objEmailBodyContant.EACTemplateBody;
                            }
                            else
                            {
                                TBody = $@"<p>The EAC No. <font color='red'>{objEmailBodyContant.EACNo}</font> is scheduled on<font color='red'>{objEmailBodyContant.Date}</font> at <font color='red'>{objEmailBodyContant.Time}</font> 
                                in <font color='red'>{objEmailBodyContant.Online_OffLine}</font> mode for <strong>Application Number : {objEmailBodyContant.ApplicationNumber},(M/s {objEmailBodyContant.ProjectName})</strong> 
                                at Central Ground Water Authority,Ministry of Jal Shakti, CSMRS Campus, Olof Palme Marg, Hauz Khas, New Delhi-110016. </p>
                                <p>For details, please login {HyperLink}</p>";
                            }
                            objEmailBodyContant.Subject = "EAC Scheduled";
                            objEmailBodyContant.EmailBody = $@"
                                    <p>Dear {objEmailBodyContant.Name},</p>
                                    {TBody}
                                    <p><strong>This is an auto-generated email.  Do not reply to this email.</strong></p>
                                    <p>Regards,</p>
                                    <p> CGWA Team</p>
                                 ";
                            break;
                        case enumQueryEvent.EACReschdules:
                            string RBody = "";
                            if (objEmailBodyContant.EACTemplateBody != "" && objEmailBodyContant.EACTemplateBody != null)
                            {
                                RBody = objEmailBodyContant.EACTemplateBody;
                            }
                            else
                            {
                                RBody = $@"<p>The EAC No.<font color='red'>{objEmailBodyContant.EACNo}</font> is re-scheduled on<font color='red'>{objEmailBodyContant.Date}</font> at <font color='red'>{objEmailBodyContant.Time}</font> in <font color='red'> 
                                        {objEmailBodyContant.Online_OffLine}</font> mode for <strong>Application Number : {objEmailBodyContant.ApplicationNumber}, (M/s {objEmailBodyContant.ProjectName})</strong> at Central Ground Water Authority,Ministry of Jal Shakti, CSMRS Campus, Olof Palme Marg, Hauz Khas, New Delhi-110016. </p>
                                    <p>For details, please login {HyperLink}</p>";
                            }
                            objEmailBodyContant.Subject = "EAC Reschduled";
                            objEmailBodyContant.EmailBody = $@"
                                    <p>Dear {objEmailBodyContant.Name},</p>
                                    {RBody} 
                                    <p><strong>This is an auto-generated email.  Do not reply to this email.</strong></p>
                                    <p>Regards,</p>
                                    <p> CGWA Team</p>
                                 ";
                            break;
                        case enumQueryEvent.EACRejected:
                            objEmailBodyContant.Subject = "Report rejected in EAC";
                            objEmailBodyContant.EmailBody = $@"
                                    <p>Dear {objEmailBodyContant.Name},</p>
                                    <p>The <strong>Application Number : {objEmailBodyContant.ApplicationNumber},({objEmailBodyContant.ProjectName})</strong> is REJECTED by Expert Appraisal Committee. </p>
                                    <p>For details, please login {HyperLink}</p>
                                    <p><strong>This is an auto-generated email.  Do not reply to this email.</strong></p>
                                    <p>Regards,</p>
                                    <p> CGWA Team</p>
                                 ";
                            break;
                        case enumQueryEvent.EACNotAttended:
                            objEmailBodyContant.Subject = "Absent in EAC";
                            objEmailBodyContant.EmailBody = $@"
                                    <p>Dear {objEmailBodyContant.Name},</p>
                                    <p>The <font color='red'>1st</font> attempt of the EAC for The <strong>Application Number : {objEmailBodyContant.ApplicationNumber},(M/s {objEmailBodyContant.ProjectName})</strong>  is over. 
                                        <font color='red'>01</font> more chance is left.</p>
                                    <p>For details, please login {HyperLink}</p>
                                    <p><strong>This is an auto-generated email.  Do not reply to this email.</strong></p>
                                    <p>Regards,</p>
                                    <p> CGWA Team</p>
                                 ";
                            break;
                        case enumQueryEvent.EACApprovedSubjectedToReviseReport:
                            objEmailBodyContant.Subject = "Application requires submission of revised report ";
                            objEmailBodyContant.EmailBody = $@"
                                    <p>Dear {objEmailBodyContant.Name},</p>
                                    <p>The EAC decision for <strong>Application Number : {objEmailBodyContant.ApplicationNumber},(M/s {objEmailBodyContant.ProjectName})</strong> requires submission of revised report within 
                                        <font color='red'>{objEmailBodyContant.Date}</font> (DATE)</p>
                                    <p>For details, please login {HyperLink}</p>
                                    <p><strong>This is an auto-generated email.  Do not reply to this email.</strong></p>
                                    <p>Regards,</p>
                                    <p> CGWA Team</p>
                                 ";
                            break;
                        case enumQueryEvent.EACRADReport:
                            objEmailBodyContant.Subject = "Application Request for Aditional Documents ";
                            objEmailBodyContant.EmailBody = $@"
                                    <p>Dear {objEmailBodyContant.Name},</p>
                                    <p>The EAC decision for <strong>Application Number : {objEmailBodyContant.ApplicationNumber},(M/s {objEmailBodyContant.ProjectName})</strong> Submit Report for Aditional Documents within 
                                        <font color='red'>{objEmailBodyContant.Date}</font> (DATE)</p>
                                    <p>For details, please login {HyperLink}</p>
                                    <p><strong>This is an auto-generated email.  Do not reply to this email.</strong></p>
                                    <p>Regards,</p>
                                    <p> CGWA Team</p>
                                 ";
                            break;
                        case enumQueryEvent.CancelEAC:
                            objEmailBodyContant.Subject = "Application Cancel for EAC ";
                            objEmailBodyContant.EmailBody = $@"
                                    <p>Dear {objEmailBodyContant.Name},</p>
                                    <p>The EAC decision for <strong>Application Number : {objEmailBodyContant.ApplicationNumber},(M/s {objEmailBodyContant.ProjectName})</strong> has been EAC Cancelled 
                                     </p>
                                    <p>For details, please login {HyperLink}</p>
                                    <p><strong>This is an auto-generated email.  Do not reply to this email.</strong></p>
                                    <p>Regards,</p>
                                    <p> CGWA Team</p>
                                 ";
                            break;
                        case enumQueryEvent.ApplicationReturnedFromChairman:
                            objEmailBodyContant.Subject = "Application returned from Chairman";
                            objEmailBodyContant.EmailBody = $@"
                                    <p>Dear {objEmailBodyContant.Name},</p>
                                    <p>The <strong>Application Number : {objEmailBodyContant.ApplicationNumber}, (M/s {objEmailBodyContant.ProjectName})</strong> has been returned from Chairman to Member. </p>
                                    <p>For details, please login {HyperLink}</p>
                                    <p><strong>This is an auto-generated email.  Do not reply to this email.</strong></p>
                                    <p>Regards,</p>
                                    <p> CGWA Team</p>
                                 ";
                            break;
                        case enumQueryEvent.ApplicationReturnedFromHOD:
                            objEmailBodyContant.Subject = "Application returned from " + userActionDetails.FromUser + "";
                            objEmailBodyContant.EmailBody = $@"
                                    <p>Dear {objEmailBodyContant.Name},</p>
                                    <p>The <strong>Application Number : {objEmailBodyContant.ApplicationNumber}, (M/s {objEmailBodyContant.ProjectName})</strong> has been returned from {userActionDetails.FromUser} to EO. </p>
                                    <p>For details, please login {HyperLink}</p>
                                    <p><strong>This is an auto-generated email.  Do not reply to this email.</strong></p>
                                    <p>Regards,</p>
                                    <p> CGWA Team</p>
                                 ";
                            break;
                        case enumQueryEvent.ApplicationReturnedFromMember:
                            objEmailBodyContant.Subject = "Application returned from " + userActionDetails.FromUser + "";
                            objEmailBodyContant.EmailBody = $@"
                                    <p>Dear {objEmailBodyContant.Name},</p>
                                    <p>The <strong>Application Number : {objEmailBodyContant.ApplicationNumber}, (M/s {objEmailBodyContant.ProjectName})</strong> returned from {userActionDetails.FromUser}. </p>
                                    <p>For details, please login {HyperLink}</p>
                                    <p><strong>This is an auto-generated email.  Do not reply to this email.</strong></p>
                                    <p>Regards,</p>
                                    <p> CGWA Team</p>
                                 ";
                            break;
                        case enumQueryEvent.ApplicationReturnedFromRecommendationStage:
                            objEmailBodyContant.Subject = "Application returned from Recommendation Stage";
                            objEmailBodyContant.EmailBody = $@"
                                    <p>Dear {objEmailBodyContant.Name},</p>
                                    <p>The <strong>Application Number : {objEmailBodyContant.ApplicationNumber}, (M/s {objEmailBodyContant.ProjectName})</strong> has been returned from Recommendation to Evaluator Stage. </p>
                                    <p>For details, please login {HyperLink}</p>
                                    <p><strong>This is an auto-generated email.  Do not reply to this email.</strong></p>
                                    <p>Regards,</p>
                                    <p> CGWA Team</p>
                                 ";
                            break;
                        case enumQueryEvent.ApplicationtoForwardByRecommendationAndApprovalStage:
                            objEmailBodyContant.Subject = "Application forwarded to " + userActionDetails.ForwardUserName + "";
                            objEmailBodyContant.EmailBody = $@"
                                    <p>Dear {objEmailBodyContant.Name},</p>
                                    <p>The <strong>Application Number : {objEmailBodyContant.ApplicationNumber}, (M/s {objEmailBodyContant.ProjectName})</strong> is successfully forwarded From {userActionDetails.FromUser} to {userActionDetails.ForwardUserName}. </p>
                                    <p>For details, please login {HyperLink}</p>
                                    <p><strong>This is an auto-generated email.  Do not reply to this email.</strong></p>
                                    <p>Regards,</p>
                                    <p> CGWA Team</p>
                                 ";
                            break;
                        case enumQueryEvent.ApplicationReturnedFromRecommendationAndApprovalStage:
                            objEmailBodyContant.Subject = "Application recommendation for rejection from " + userActionDetails.FromUser + "";
                            objEmailBodyContant.EmailBody = $@"
                                    <p>Dear {objEmailBodyContant.Name},</p>
                                    <p>The <strong>Application Number : {objEmailBodyContant.ApplicationNumber}, (M/s {objEmailBodyContant.ProjectName})</strong> is successfully recommendation  rejected From {userActionDetails.FromUser}. </p>
                                    <p>For details, please login {HyperLink}</p>
                                    <p><strong>This is an auto-generated email.  Do not reply to this email.</strong></p>
                                    <p>Regards,</p>
                                    <p> CGWA Team</p>
                                 ";
                            break;

                        case enumQueryEvent.NOCAPChargesVerificationRejected:
                            objEmailBodyContant.Subject = "NOCAP Charges Verification Rejected";
                            objEmailBodyContant.EmailBody = $@"
                                    <p>Dear {objEmailBodyContant.Name},</p>
                                    <p>The <strong>Application Number : {objEmailBodyContant.ApplicationNumber},(M/s {objEmailBodyContant.ProjectName})</strong> is REJECTED by NOCAP Charges Verification. </p>
                                    <p><strong>Approving Officer's Remarks :</strong>{objEmailBodyContant.EACTemplateBody}</p>
                                    <p>For details, please login {HyperLink}</p>
                                    <p><strong>This is an auto-generated email.  Do not reply to this email.</strong></p>
                                    <p>Regards,</p>
                                    <p> CGWA Team</p>
                                 ";
                            break;
                        case enumQueryEvent.ChargesApprovedByHODForPendingChargesVerification:
                            objEmailBodyContant.Subject = "Approved pending charges";
                            objEmailBodyContant.EmailBody = $@"
                                    <p>Dear {objEmailBodyContant.Name},</p>
                                    <p>The pending charges <strong>Total Amount : {objEmailBodyContant.Amount}</strong> for <strong>Application Number : {objEmailBodyContant.ApplicationNumber}, (M/s {objEmailBodyContant.ProjectName})</strong> is approved by Regional Director. </p>
                                    <p><strong>Approving Officer's Remarks :</strong>{objEmailBodyContant.EACTemplateBody}</p>                                   
                                    <p>For details, please login {HyperLink}</p>
                                    <p><strong>This is an auto-generated email.  Do not reply to this email.</strong></p>
                                    <p>Regards,</p>
                                    <p> CGWA Team</p>
                                 ";
                            break;
                        case enumQueryEvent.InvoiceGenerated:
                            objEmailBodyContant.Subject = "Bhuneer - Invoice Has Been Generated";
                            objEmailBodyContant.EmailBody = $@"
                                    <p>Dear {objEmailBodyContant.Name},</p>
                                    <p>This is to inform you that your invoice:-{objEmailBodyContant.invoiceId} of <strong> Amount : {objEmailBodyContant.Amount}</strong> for <strong>Application Number : {objEmailBodyContant.ApplicationNumber}, (M/s {objEmailBodyContant.ProjectName})</strong> </p>
                                    <p>For details, please login {HyperLink}</p>
                                    <p><strong>This is an auto-generated email.  Do not reply to this email.</strong></p>
                                    <p>Regards,</p>
                                    <p> CGWA Team</p>
                                 ";
                            break;
                        case enumQueryEvent.SiteInspectionApproved:
                            objEmailBodyContant.Subject = "Application Site Inspection Approved";
                            objEmailBodyContant.EmailBody = $@"
                                    <p>Dear {objEmailBodyContant.Name},</p>
                                    <p>The <strong>Application Number : {objEmailBodyContant.ApplicationNumber}, (M/s {objEmailBodyContant.ProjectName})</strong> has been Site Inspection Approved. </p>
                                    <p>For details, please login {HyperLink}</p>
                                    <p><strong>This is an auto-generated email.  Do not reply to this email.</strong></p>
                                    <p>Regards,</p>
                                    <p> CGWA Team</p>
                                 ";
                            break;
                        case enumQueryEvent.SelfInspectionDone:
                            objEmailBodyContant.Subject = "Self Inspection submitted successfully";
                            objEmailBodyContant.EmailBody = $@"
                                    <p>Dear {objEmailBodyContant.Name},</p>
                                    <p>The self-inspection for <strong>Application Number : {objEmailBodyContant.ApplicationNumber}, (M/s {objEmailBodyContant.ProjectName})</strong> submitted successfully. </p>
                                    <p>For details, please login {HyperLink}</p>
                                    <p><strong>This is an auto-generated email.  Do not reply to this email.</strong></p>
                                    <p>Regards,</p>
                                    <p> CGWA Team</p>
                                 ";
                            break;
                        case enumQueryEvent.RenewalPaymentSuccesful:
                            objEmailBodyContant.Subject = "Payment Succesful";
                            objEmailBodyContant.EmailBody = $@"
                                    <p>Dear {objEmailBodyContant.Name},</p>
                                    <p>The payment of  <strong> Rs. {objEmailBodyContant.Amount} for Application Number : {objEmailBodyContant.ApplicationNumber}, (M/s {objEmailBodyContant.ProjectName})</strong> has been
                                        successfully made. Thank you for your transaction. </p>
                                    <p>For details, please login {HyperLink}</p>
                                    <p><strong>This is an auto-generated email.  Do not reply to this email.</strong></p>
                                    <p>Regards,</p>
                                    <p> CGWA Team</p>
                                 ";
                            break;
                        case enumQueryEvent.RenewalPaymentFailed:
                            objEmailBodyContant.Subject = "Payment Failed";
                            objEmailBodyContant.EmailBody = $@"
                                    <p>Dear {objEmailBodyContant.Name},</p>
                                   
                                    <p>The payment for <strong>Application Number : {objEmailBodyContant.ApplicationNumber}, (M/s {objEmailBodyContant.ProjectName})</strong> is FAILED. Please try again after <font color='red'>24 
                                        hours</font> .</p>
                                    <p>For details, please login {HyperLink}</p>
                                    <p><strong>This is an auto-generated email.  Do not reply to this email.</strong></p>
                                    <p>Regards,</p>
                                    <p> CGWA Team</p>
                                 ";
                            break;
                        case enumQueryEvent.RenewalPaymentPending:
                            objEmailBodyContant.Subject = "Payment Pending";
                            objEmailBodyContant.EmailBody = $@"
                                    <p>Dear {objEmailBodyContant.Name},</p>
                                    <p>The payment for <strong>Application Number : {objEmailBodyContant.ApplicationNumber}, (M/s {objEmailBodyContant.ProjectName})</strong> is PENDING. Please check after some time.
                                    <p>For details, please login {HyperLink}</p>
                                    <p><strong>This is an auto-generated email.  Do not reply to this email.</strong></p>
                                    <p>Regards,</p>
                                    <p> CGWA Team</p>
                                 ";
                            break;
                        case enumQueryEvent.ApplicationForwardedForPendingChargesVerification:
                            objEmailBodyContant.Subject = "Application submitted for verification of pending charges";
                            objEmailBodyContant.EmailBody = $@"
                                    <p>Dear {objEmailBodyContant.Name},</p>
                                    <p>The <strong>Application Number : {objEmailBodyContant.ApplicationNumber}, (M/s {objEmailBodyContant.ProjectName})</strong> is forwarded to Evaluator for verification of pending charges, if any.
                                    <p>For details, please login {HyperLink}</p>
                                    <p><strong>This is an auto-generated email.  Do not reply to this email.</strong></p>
                                    <p>Regards,</p>
                                    <p> CGWA Team</p>
                                 ";
                            break;
                        case enumQueryEvent.AssignToHODForPendingChargesVerification:
                            objEmailBodyContant.Subject = "Application submitted for approval of pending charges";
                            objEmailBodyContant.EmailBody = $@"
                                    <p>Dear {objEmailBodyContant.Name},</p>
                                    <p>The <strong>Application Number : {objEmailBodyContant.ApplicationNumber}, (M/s {objEmailBodyContant.ProjectName})</strong> is forwarded to Regional Director for approval of pending charges, if any.
                                    <p>For details, please login {HyperLink}</p>
                                    <p><strong>This is an auto-generated email.  Do not reply to this email.</strong></p>
                                    <p>Regards,</p>
                                    <p> CGWA Team</p>
                                 ";
                            break;
                        case enumQueryEvent.RenewalApplicationSubmission:
                            objEmailBodyContant.Subject = "Renewal application submitted successfully";
                            objEmailBodyContant.EmailBody = $@"
                                    <p>Dear {objEmailBodyContant.Name},</p>
                                    <p>Renewal application submitted successfully. Application details are : <strong>Application Number : {objEmailBodyContant.ApplicationNumber} Name of the project : (M/s {objEmailBodyContant.ProjectName})</strong> Please note application number for future reference. For regular updates of the application,
                                    <p>please login {HyperLink}</p>
                                    <p><strong>This is an auto-generated email.  Do not reply to this email.</strong></p>
                                    <p>Regards,</p>
                                    <p> CGWA Team</p>
                                 ";
                            break;
                        case enumQueryEvent.ApplicationForwardedToEO:
                            objEmailBodyContant.Subject = "Application forwarded to Evaluation stage";
                            objEmailBodyContant.EmailBody = $@"
                                    <p>Dear {objEmailBodyContant.Name},</p>
                                    <p>The application submitted successfully. Application details are : <strong>Application Number : {objEmailBodyContant.ApplicationNumber} , (M/s {objEmailBodyContant.ProjectName})</strong>  is forwarded to Evaluation stage.,
                                    <p>For details, please login {HyperLink}</p>
                                    <p><strong>This is an auto-generated email.  Do not reply to this email.</strong></p>
                                    <p>Regards,</p>
                                    <p> CGWA Team</p>
                                 ";
                            break;

                        case enumQueryEvent.FirstRaiseQueryAlert1:
                            objEmailBodyContant.Subject = "Raise Query Reminder";
                            objEmailBodyContant.EmailBody = $@"
                                    <p>Dear {objEmailBodyContant.Name},</p>
                                    <p>Kindly reply to the query raised on the Application no. <strong>Application Number : {objEmailBodyContant.ApplicationNumber} , (M/s {objEmailBodyContant.ProjectName})</strong>  within 05 days to avoid the rejection of application.,
                                    <p>For details, please login {HyperLink}</p>
                                    <p><strong>This is an auto-generated email.  Do not reply to this email.</strong></p>
                                    <p>Regards,</p>
                                    <p> CGWA Team</p>
                                 ";
                            break;
                        case enumQueryEvent.FirstRaiseQueryAlert2:
                            objEmailBodyContant.Subject = "Raise Query Final Reminder";
                            objEmailBodyContant.EmailBody = $@"
                                    <p>Dear {objEmailBodyContant.Name},</p>
                                    <p>Kindly reply to the query raised on the Application no. <strong>Application Number : {objEmailBodyContant.ApplicationNumber} , (M/s {objEmailBodyContant.ProjectName})</strong>  within 03 days, failing which the application will be auto-rejected.,
                                    <p>For details, please login {HyperLink}</p>
                                    <p><strong>This is an auto-generated email.  Do not reply to this email.</strong></p>
                                    <p>Regards,</p>
                                    <p> CGWA Team</p>
                                 ";
                            break;
                        case enumQueryEvent.FirstRaiseQueryAlert3:
                            objEmailBodyContant.Subject = "Application Auto Rejected";
                            objEmailBodyContant.EmailBody = $@"
                                    <p>Dear {objEmailBodyContant.Name},</p>
                                    <p> <strong>Application Number : {objEmailBodyContant.ApplicationNumber} , (M/s {objEmailBodyContant.ProjectName})</strong>  has been auto-rejected due to non submission of Query Response.,
                                    <p>For details, please login {HyperLink}</p>
                                    <p><strong>This is an auto-generated email.  Do not reply to this email.</strong></p>
                                    <p>Regards,</p>
                                    <p> CGWA Team</p>
                                 ";
                            break;

                        case enumQueryEvent.SecondRaiseQueryAlert1:
                            objEmailBodyContant.Subject = "Raise Query Reminder";
                            objEmailBodyContant.EmailBody = $@"
                                    <p>Dear {objEmailBodyContant.Name},</p>
                                    <p>Kindly reply to the query raised on the Application no. <strong>Application Number : {objEmailBodyContant.ApplicationNumber} , (M/s {objEmailBodyContant.ProjectName})</strong>  within 03 days to avoid the rejection of application.,
                                    <p>For details, please login {HyperLink}</p>
                                    <p><strong>This is an auto-generated email.  Do not reply to this email.</strong></p>
                                    <p>Regards,</p>
                                    <p> CGWA Team</p>
                                 ";
                            break;
                        case enumQueryEvent.SecondRaiseQueryAlert2:
                            objEmailBodyContant.Subject = "Application Auto Rejected";
                            objEmailBodyContant.EmailBody = $@"
                                    <p>Dear {objEmailBodyContant.Name},</p>
                                    <p> <strong>Application Number : {objEmailBodyContant.ApplicationNumber} , (M/s {objEmailBodyContant.ProjectName})</strong>  has been auto-rejected due to non submission of Query Response.,
                                    <p>For details, please login {HyperLink}</p>
                                    <p><strong>This is an auto-generated email.  Do not reply to this email.</strong></p>
                                    <p>Regards,</p>
                                    <p> CGWA Team</p>
                                 ";
                            break;
                        case enumQueryEvent.ChargeRevisionScheduleMeeting:
                            string TaBody = "";
                            if (objEmailBodyContant.EACTemplateBody != "" && objEmailBodyContant.EACTemplateBody != null)
                            {
                                TaBody = objEmailBodyContant.EACTemplateBody;
                            }
                            else
                            {
                                TaBody = "";
                            }
                            objEmailBodyContant.Subject = $@"Schedule of {objEmailBodyContant.objCRCSchedule.MeetingId} Meeting -Charge Revision Cases under BhuNeer App Portal.";
                            objEmailBodyContant.EmailBody = $@"
                                    <p>Dear Committee Members,</p>
                                    {TaBody}
                                    <p><strong>This is an auto-generated email.  Do not reply to this email.</strong></p>
                                    <p>Regards,</p>
                                    <p> CGWA Team</p>
                                 ";
                            break; 
                    }

                    var data = await ContantFormatBody(objEmailBodyContant);
                    return (data.Item1, data.Item2, data.Item3);
                }
                else
                {
                    return (objEmailBodyContant, 1, "Offline Email");
                }
            }
            catch (Exception ex)
            {
                return (objEmailBodyContant, 0, ex.Message);
            }
        }

        private async Task<(EmailAndSMSBodyContant, int, string)> ContantFormatBody(EmailAndSMSBodyContant bodyContant)
        {
            MailLogs mailLog = new MailLogs();
            int ReturnValue = 0;
            string ReturnMessage = "";
            bool IsMailFired = Convert.ToBoolean(_configuration.GetSection("AppSettings:IsMailFire").Value);
            try
            {
                MailMessage message = new MailMessage();
                ServicePointManager.ServerCertificateValidationCallback += (s, ce, ca, p) => true;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                SmtpClient smtp = new SmtpClient(_emailSettings.SmtpHostIp, _emailSettings.SmtpHostPort);

                message.From = new MailAddress(_emailSettings.FromMail);
                message.Subject = bodyContant.Subject;
                if (bodyContant.objCRCSchedule.ListCRCCommittee.Count > 0)
                {
                    // For Charge Revision
                    foreach (var mCC in bodyContant.objCRCSchedule.ListCRCCommittee)
                    {
                        message.To.Add(new MailAddress(mCC.Email.Trim()));
                    }
                }
                else
                {
                message.To.Add(new MailAddress(bodyContant.UserEmail.Trim()));
                }
                if (bodyContant.MailCC != null && bodyContant.MailCC != "")
                {
                    string[] splitCC = bodyContant.MailCC.Split(',');
                    foreach (var mCC in splitCC)
                    {
                        message.CC.Add(new MailAddress(mCC.Trim()));
                    }
                }
                if (bodyContant.MailBCC != null && bodyContant.MailBCC != "")
                {
                    string[] split = bodyContant.MailBCC.Split(',');
                    foreach (var mitem in split)
                    {
                        message.Bcc.Add(new MailAddress(mitem.Trim()));
                    }
                }
                message.IsBodyHtml = true;
                message.BodyEncoding = Encoding.UTF8;
                message.Body = bodyContant.EmailBody;

                smtp.UseDefaultCredentials = false;
                smtp.EnableSsl = true;
                smtp.Credentials = new NetworkCredential(_emailSettings.NetworkUserName, _emailSettings.NetworkPassword);
                smtp.DeliveryMethod = SmtpDeliveryMethod.Network;

                // Fill in MailLogs object
                mailLog.ApplicationCode = bodyContant.ApplicationCode;
                mailLog.MailType = bodyContant.QueryEvent.ToString();
                mailLog.UserId = bodyContant.UserID;
                mailLog.OTP = bodyContant.EmailOTP;
                mailLog.FromUser = _emailSettings.FromMail;
                mailLog.ToUser = bodyContant.UserEmail;
                mailLog.Subject = message.Subject;
                mailLog.TemplateBody = message.Body;
                mailLog.GmailBCCMail = bodyContant.MailBCC;
                mailLog.GmailCCMail = bodyContant.MailCC;
                try
                {
                    bool SendMailByGmail = Convert.ToBoolean(_configuration.GetSection("AppSettings:SendMailByGmail").Value);
                    if (SendMailByGmail)
                    {
                        var rdata = await SendEmailOnGmail(mailLog);
                        bodyContant.IsMailSent = rdata.Item1 == 1 ? true : false;
                        mailLog.IsSuccess = true;
                        mailLog.MessageResponse = "MAIL WILL NOT SENT BY OFFLINE";
                    }
                    else
                    {
                        if (IsMailFired)
                        {
                            await smtp.SendMailAsync(message);
                            mailLog.IsSuccess = true;
                            bodyContant.IsMailSent = true;
                            mailLog.MessageResponse = "Mail Sent Successfully";
                        }
                        else
                        {
                            mailLog.IsSuccess = true;
                            mailLog.MessageResponse = "MAIL WILL NOT SENT BY OFFLINE";
                        }
                    }

                    ReturnValue = 1;
                    ReturnMessage = mailLog.MessageResponse;
                }
                catch (SmtpException ex)
                {
                    bodyContant.IsMailSent = false;
                    mailLog.IsSuccess = false;
                    mailLog.MessageResponse = $"SEND MAIL FAILURE: {ex.Message} StatusCode: {ex.StatusCode} {ex.InnerException?.ToString()}";
                    ReturnValue = 0;
                    ReturnMessage = mailLog.MessageResponse;
                }

                // Save MailLogs regardless of success or failure
                var logResult = await SP_SaveEmailResponse(mailLog);
                // Return the result based on the email sending attempt
                return (bodyContant, ReturnValue, ReturnMessage);
            }
            catch (Exception ex)
            {
                bodyContant.IsMailSent = false;
                // Handle any unexpected exceptions
                mailLog.IsSuccess = false;
                mailLog.MessageResponse = $"EXCEPTION: {ex.Message}";
                var logResult = await SP_SaveEmailResponse(mailLog);
                return (bodyContant, 0, mailLog.MessageResponse);
            }

        }

        #endregion

        #region SEND SMS  
        public async Task<(EmailAndSMSBodyContant, int, string)> SendSms(EmailAndSMSBodyContant sMSBodyContant)
        {
            string Senturl = "";
            bool IsSMSFired = Convert.ToBoolean(_configuration.GetSection("AppSettings:IsSMSFire").Value);
            try
            {
                if (IsSMSFired)
                {
                    // Send SMS using SmsService
                    var (responseBody, url) = await SendSmsAsync(sMSBodyContant);
                    Senturl = url;
                    // Log SMS sending result
                    var smsLog = new SmsLogs
                    {
                        MobileNumber = sMSBodyContant.MobileNo,
                        OTP = sMSBodyContant.SMSOTP,
                        MessageResponse = responseBody,
                        Url = Senturl,
                        IsSuccess = (responseBody == "" || responseBody.Contains("EXCEPTION")) ? false : true, // Assuming success if no exception is thrown- - Akash
                    };
                    sMSBodyContant.IsSmsSent = smsLog.IsSuccess;
                    // Save SMS log to database
                    var (logResult, logMessage) = await SP_UpsertSmsLog(smsLog);

                    if (logResult == 1)
                    {
                        // Success SMS- Akash
                        if (smsLog.IsSuccess)
                        {
                            return (sMSBodyContant, 1, "SMS sent successfully");
                        }
                        else
                        {
                            return (sMSBodyContant, 1, "SMS log created successfully");
                        }
                    }
                    else
                    {
                        return (sMSBodyContant, 0, $"Failed to save SMS log: {logMessage}");
                    }
                }
                else
                {
                    return (sMSBodyContant, 1, $"Ofline SMS ");
                }
            }
            catch (Exception ex)
            {
                // Log SMS sending failure
                var smsLog = new SmsLogs
                {
                    MobileNumber = sMSBodyContant.MobileNo,
                    OTP = sMSBodyContant.SMSOTP,
                    MessageResponse = ex.Message,
                    Url = Senturl,
                    IsSuccess = false,
                };

                // Save SMS log to database
                var (logResult, logMessage) = await SP_UpsertSmsLog(smsLog);

                return (sMSBodyContant, 0, $"Failed to send SMS: {ex.Message}");
            }
        }
        public async Task<(int, string)> SP_UpsertSmsLog(SmsLogs objSL)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@UserId", objSL.UserId, DbType.Int64);
                    parameters.Add("@MobileNumber", objSL.MobileNumber, DbType.String);
                    parameters.Add("@OTP", objSL.OTP, DbType.String);
                    parameters.Add("@Url", objSL.Url, DbType.String);
                    parameters.Add("@MessageResponse", objSL.MessageResponse, DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    await connection.QueryAsync("sp_SaveSmsResponse", parameters, commandType: System.Data.CommandType.StoredProcedure);

                    ReturnValue = parameters.Get<int>("@OutputID");
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (0, ex.Message);
            }
        }
        private async Task<(string, string)> SendSmsAsync(EmailAndSMSBodyContant sMSBodyContant)
        {
            //var message = string.Format(_smsApiSettings.MessageTemplate, sMSBodyContant.SMSOTP);

            var dataAndtime = sMSBodyContant.Date + "-" + sMSBodyContant.Time;

            sMSBodyContant.Signature = "";
            sMSBodyContant.DltEntityId = "1001515520000017409";
            sMSBodyContant.DltTemplateId = "";



            switch (sMSBodyContant.QueryEvent)
            {
                case enumQueryEvent.NewUserRegistrationOTP:
                    sMSBodyContant.SMSBody = $@"NOCAP- One Time Password (OTP) is :{sMSBodyContant.SMSOTP} -CGWA";
                    //One Time Password (OTP) for username:{sMSBodyContant.UserEmail} is {sMSBodyContant.SMSOTP}. -CGWA
                    // NOCAP- One Time Password (OTP) is :{sMSBodyContant.SMSOTP} -CGWA
                    sMSBodyContant.Signature = "NOCOTP";
                    sMSBodyContant.DltTemplateId = "1007161718802381027";

                    break;
                case enumQueryEvent.OTPlogin:
                    sMSBodyContant.SMSBody = $@"NOCAP- One Time Password (OTP) is :{sMSBodyContant.SMSOTP} -CGWA";
                    //{sMSBodyContant.SMSOTP} is the OTP for NOCAP login.- CGWA
                    sMSBodyContant.Signature = "NOCOTP";
                    sMSBodyContant.DltTemplateId = "1007161718802381027";

                    break;
                case enumQueryEvent.ApplicationSubmitted:
                    sMSBodyContant.SMSBody = $@"Dear {sMSBodyContant.Name}, Application No. {sMSBodyContant.ApplicationNumber} Submitted Successfully. For details, please login to portal - CGWA";
                    sMSBodyContant.Signature = "CGWADL";
                    sMSBodyContant.DltTemplateId = "1007171947363456433";
                    break;
                case enumQueryEvent.QueryResponseByPP:
                    sMSBodyContant.SMSBody = $@"Dear {sMSBodyContant.Name}, Application No. {sMSBodyContant.ApplicationNumber} Query Response Submitted Successfully. For details, please login to portal - CGWA";
                    sMSBodyContant.Signature = "CGWADL";
                    sMSBodyContant.DltTemplateId = "1007171947363456433";
                    break;

                case enumQueryEvent.ApplicationRejected:
                    sMSBodyContant.SMSBody = $@"Dear {sMSBodyContant.Name}, Application No. {sMSBodyContant.ApplicationNumber} is REJECTED. For details, please login to Portal - CGWA";
                    sMSBodyContant.Signature = "CGWADL";
                    sMSBodyContant.DltTemplateId = "1007171947374180020";
                    break;

                case enumQueryEvent.ApplicationQueryRaise:
                    sMSBodyContant.SMSBody = $@"Dear {sMSBodyContant.Name}, Query has been raised for application no. {sMSBodyContant.ApplicationNumber} . For details, please login to Portal - CGWA";
                    sMSBodyContant.Signature = "CGWADL";
                    sMSBodyContant.DltTemplateId = "1007171947377282154";
                    break;

                case enumQueryEvent.ApplicationtoEACbyEO:
                    sMSBodyContant.SMSBody = $@"Dear {sMSBodyContant.Name}, The Application No. {sMSBodyContant.ApplicationNumber} has been forwarded to EAC stage. For details, please login to Portal - CGWA";
                    sMSBodyContant.Signature = "CGWADL";
                    sMSBodyContant.DltTemplateId = "1007171947381981481";
                    break;

                case enumQueryEvent.ApplicationtoRejectedbyEO:
                    sMSBodyContant.SMSBody = $@"Dear {sMSBodyContant.Name}, The Application No. {sMSBodyContant.ApplicationNumber} has been forwarded to Evaluation stage. For details, please login to Portal - CGWA";
                    sMSBodyContant.Signature = "CGWADL";
                    sMSBodyContant.DltTemplateId = "1007171947381981481";
                    break;

                case enumQueryEvent.ApplicationApprovedByAO:
                    sMSBodyContant.SMSBody = $@"Dear {sMSBodyContant.Name}, The Application No. {sMSBodyContant.ApplicationNumber} is successfully Approved, please login to Portal- CGWA";
                    sMSBodyContant.Signature = "CGWADL";
                    sMSBodyContant.DltTemplateId = "1007171947389981422";
                    break;

                case enumQueryEvent.NOCGenerated:
                    sMSBodyContant.SMSBody = $@"Dear {sMSBodyContant.Name}, No Objection Certificate for Application No. {sMSBodyContant.ApplicationNumber} Project {sMSBodyContant.ProjectName} has been generated. For details, please login to Portal - CGWA";
                    sMSBodyContant.Signature = "CGWADL";
                    sMSBodyContant.DltTemplateId = "1007171947394874895";
                    break;

                case enumQueryEvent.PaymentPending:
                    sMSBodyContant.SMSBody = $@"Dear {sMSBodyContant.Name}, Payment of Rs. {sMSBodyContant.Amount} for Application No.{sMSBodyContant.ApplicationNumber} is PENDING, please check after 24hrs. For details, please login to Portal - CGWA";
                    sMSBodyContant.Signature = "CGWADL";
                    sMSBodyContant.DltTemplateId = "1007171947406976246";
                    break;

                case enumQueryEvent.PaymentSuccesful:
                    sMSBodyContant.SMSBody = $@"Dear {sMSBodyContant.Name}, Payment of Rs. {sMSBodyContant.Amount} for Application No. {sMSBodyContant.ApplicationNumber} has been successfully made. For details, please login to Portal - CGWA";
                    sMSBodyContant.Signature = "CGWADL";
                    sMSBodyContant.DltTemplateId = "1007171947397577086";
                    break;

                case enumQueryEvent.PaymentFailed:
                    sMSBodyContant.SMSBody = $@"Dear {sMSBodyContant.Name}, Payment of Rs. {sMSBodyContant.Amount} for Application No. {sMSBodyContant.ApplicationNumber} has been FAILED. For details, please login to Portal - CGWA";
                    sMSBodyContant.Signature = "CGWADL";
                    sMSBodyContant.DltTemplateId = "1007171947404236248";
                    break;

                case enumQueryEvent.EACStatus:
                    sMSBodyContant.SMSBody = $@"Dear {sMSBodyContant.Name} , Application No. {sMSBodyContant.ApplicationNumber} has been {sMSBodyContant.EACNo} by Expert Appraisal Committee. For details, please login to Portal - CGWA";
                    sMSBodyContant.Signature = "CGWADL";
                    sMSBodyContant.DltTemplateId = "1007171947385712124";
                    break;

                case enumQueryEvent.EACScheduled:
                    sMSBodyContant.SMSBody = $@"Dear {sMSBodyContant.Name}, {sMSBodyContant.EACNo} Expert Appraisal Committee scheduled on {dataAndtime} in {sMSBodyContant.Online_OffLine} Mode for Application No {sMSBodyContant.ApplicationNumber}. For details, please login to Portal - CGWA";
                    sMSBodyContant.Signature = "CGWADL";
                    sMSBodyContant.DltTemplateId = "1007171947411230612";
                    break;

                case enumQueryEvent.EACReschdules:
                    sMSBodyContant.SMSBody = $@"Dear {sMSBodyContant.Name}, {sMSBodyContant.EACNo} Expert Appraisal Committee re-scheduled on {dataAndtime} in {sMSBodyContant.Online_OffLine} Mode for Application No {sMSBodyContant.ApplicationNumber}. For details, please login to Portal - CGWA";
                    sMSBodyContant.Signature = "CGWADL";
                    sMSBodyContant.DltTemplateId = "1007171947417407199";
                    break;

                case enumQueryEvent.EACRejected:
                    sMSBodyContant.SMSBody = $@"Dear {sMSBodyContant.Name}, Application No {sMSBodyContant.ApplicationNumber}. is REJECTED by Expert Appraisal Committee. For details, please login to Portal - CGWA";
                    sMSBodyContant.Signature = "CGWADL";
                    sMSBodyContant.DltTemplateId = "1007171947420881366";
                    break;

                case enumQueryEvent.EACNotAttended:
                    sMSBodyContant.SMSBody = $@"Dear {sMSBodyContant.Name}, The attempt no. of EAC for Application No {sMSBodyContant.ApplicationNumber}. is over. For details, please login to Portal - CGWA";
                    sMSBodyContant.Signature = "CGWADL";
                    sMSBodyContant.DltTemplateId = "1007171947423501592";
                    break;

                case enumQueryEvent.EACApprovedSubjectedToReviseReport:
                    sMSBodyContant.SMSBody = $@"Dear {sMSBodyContant.Name}, EAC decision for Application No {sMSBodyContant.ApplicationNumber} requires submission of revised report. please submit within time. For details, please login to Portal - CGWA";
                    sMSBodyContant.Signature = "CGWADL";
                    sMSBodyContant.DltTemplateId = "1007171947427641626";
                    break;
                case enumQueryEvent.EACRADReport:
                    sMSBodyContant.SMSBody = $@"Dear {sMSBodyContant.Name}, EAC decision for Application No {sMSBodyContant.ApplicationNumber} requires Submit Report for Aditional Documents. please submit within time. For details, please login to Portal - CGWA";
                    sMSBodyContant.Signature = "CGWADL";
                    sMSBodyContant.DltTemplateId = "1007171947427641626";
                    break;
                case enumQueryEvent.CancelEAC:
                    sMSBodyContant.SMSBody = $@"Dear {sMSBodyContant.Name}, EAC decision for Application No {sMSBodyContant.ApplicationNumber} is Cancel by Expert Appraisal Committee. For details, please login to Portal - CGWA";
                    sMSBodyContant.Signature = "CGWADL";
                    sMSBodyContant.DltTemplateId = "1007171947427641626";
                    break;

                case enumQueryEvent.ApplicationReturnedFromChairman:
                    sMSBodyContant.SMSBody = $@"Dear {sMSBodyContant.Name}, Application No {sMSBodyContant.ApplicationNumber} returned from Chairman. For details, please login to portal - CGWA";
                    sMSBodyContant.Signature = "CGWADL";
                    sMSBodyContant.DltTemplateId = "1007171947427641626";
                    break;
                case enumQueryEvent.ApplicationReturnedFromMember:
                    sMSBodyContant.SMSBody = $@"Dear {sMSBodyContant.Name}, Application No {sMSBodyContant.ApplicationNumber} returned from Member. For details, please login to portal - CGWA";
                    sMSBodyContant.Signature = "CGWADL";
                    sMSBodyContant.DltTemplateId = "1007171947427641626";
                    break;
                case enumQueryEvent.ApplicationReturnedFromRecommendationStage:
                    sMSBodyContant.SMSBody = $@"Dear {sMSBodyContant.Name}, Application No {sMSBodyContant.ApplicationNumber} returned from Recommendation Stage. For details, please login to portal - CGWA";
                    sMSBodyContant.Signature = "CGWADL";
                    sMSBodyContant.DltTemplateId = "1007171947427641626";
                    break;
                case enumQueryEvent.ApplicationReturnedFromRecommendationAndApprovalStage:
                    sMSBodyContant.SMSBody = $@"Dear {sMSBodyContant.Name}, Application No {sMSBodyContant.ApplicationNumber} returned from Recommendation & Approval Stage. For details, please login to portal - CGWA";
                    sMSBodyContant.Signature = "CGWADL";
                    sMSBodyContant.DltTemplateId = "1007171947427641626";
                    break;

                case enumQueryEvent.NOCAPChargesVerificationRejected:
                    sMSBodyContant.SMSBody = $@"Dear {sMSBodyContant.Name}, Application No {sMSBodyContant.ApplicationNumber}. is REJECTED by Expert Appraisal Committee. For details, please login to Portal - CGWA";
                    sMSBodyContant.Signature = "CGWADL";
                    sMSBodyContant.DltTemplateId = "1007171947420881366";
                    break;

                case enumQueryEvent.ChargesApprovedByHODForPendingChargesVerification:
                    sMSBodyContant.SMSBody = $@"Dear {sMSBodyContant.Name}, The pending charges are approved and Total Amount Pending : {sMSBodyContant.Amount} for Application No {sMSBodyContant.ApplicationNumber} . For details, please login to portal - CGWA";
                    sMSBodyContant.Signature = "CGWADL";
                    sMSBodyContant.DltTemplateId = "1007171947427641626";
                    break;

                case enumQueryEvent.SiteInspectionApproved:
                    sMSBodyContant.SMSBody = $@"Dear {sMSBodyContant.Name}, Application No {sMSBodyContant.ApplicationNumber} Site Inspection Approved. For details, please login to portal - CGWA";
                    sMSBodyContant.Signature = "CGWADL";
                    sMSBodyContant.DltTemplateId = "1007171947427641626";
                    break;

                case enumQueryEvent.SelfInspectionDone:
                    sMSBodyContant.SMSBody = $@"Dear {sMSBodyContant.Name}, Self Inspection for Application No {sMSBodyContant.ApplicationNumber} Submitted Successfully. For details, please login to portal - CGWA";
                    sMSBodyContant.Signature = "CGWADL";
                    sMSBodyContant.DltTemplateId = "1007171947427641626";
                    break;

                case enumQueryEvent.RenewalPaymentPending:
                    sMSBodyContant.SMSBody = $@"Dear {sMSBodyContant.Name}, Payment of Rs. {sMSBodyContant.Amount} for Application No.{sMSBodyContant.ApplicationNumber} is PENDING, please check after 24hrs. For details, please login to Portal - CGWA";
                    sMSBodyContant.Signature = "CGWADL";
                    sMSBodyContant.DltTemplateId = "1007171947406976246";
                    break;

                case enumQueryEvent.RenewalPaymentSuccesful:
                    sMSBodyContant.SMSBody = $@"Dear {sMSBodyContant.Name}, Payment of Rs. {sMSBodyContant.Amount} for Application No. {sMSBodyContant.ApplicationNumber} has been successfully made. For details, please login to Portal - CGWA";
                    sMSBodyContant.Signature = "CGWADL";
                    sMSBodyContant.DltTemplateId = "1007171947397577086";
                    break;

                case enumQueryEvent.RenewalPaymentFailed:
                    sMSBodyContant.SMSBody = $@"Dear {sMSBodyContant.Name}, Payment of Rs. {sMSBodyContant.Amount} for Application No. {sMSBodyContant.ApplicationNumber} has been FAILED. For details, please login to Portal - CGWA";
                    sMSBodyContant.Signature = "CGWADL";
                    sMSBodyContant.DltTemplateId = "1007171947404236248";
                    break;

                case enumQueryEvent.ApplicationForwardedForPendingChargesVerification:
                    sMSBodyContant.SMSBody = $@"Dear {sMSBodyContant.Name}, The Application No. {sMSBodyContant.ApplicationNumber} is forwarded for verification of pending charges if any. For details, please login to Portal - CGWA";
                    sMSBodyContant.Signature = "CGWADL";
                    sMSBodyContant.DltTemplateId = "1007171947427641626";
                    break;

                case enumQueryEvent.AssignToHODForPendingChargesVerification:
                    sMSBodyContant.SMSBody = $@"Dear {sMSBodyContant.Name}, The Application No. {sMSBodyContant.ApplicationNumber} is forwarded for approval of pending charges if any. For details, please login to Portal - CGWA";
                    sMSBodyContant.Signature = "CGWADL";
                    sMSBodyContant.DltTemplateId = "1007171947427641626";
                    break;

                case enumQueryEvent.RenewalApplicationSubmission:
                    sMSBodyContant.SMSBody = $@"Dear {sMSBodyContant.Name}, Application No. {sMSBodyContant.ApplicationNumber} for renewal submitted successfully. For details, please login to Portal - CGWA";
                    sMSBodyContant.Signature = "CGWADL";
                    sMSBodyContant.DltTemplateId = "1007171947427641626";
                    break;

                case enumQueryEvent.ApplicationForwardedToEO:
                    sMSBodyContant.SMSBody = $@"Dear {sMSBodyContant.Name}, Application No. {sMSBodyContant.ApplicationNumber} has been forwarded to Evaluation Stage. For details, please login to Portal - CGWA";
                    sMSBodyContant.Signature = "CGWADL";
                    sMSBodyContant.DltTemplateId = "1007171947427641626";
                    break;
                case enumQueryEvent.WorkDelegation:
                    sMSBodyContant.SMSBody = $@"Dear {sMSBodyContant.Name}, You have Assigned Work For User {sMSBodyContant.UserName} between {sMSBodyContant.FromDate?.ToString("dd/MM/yyyy")} - {sMSBodyContant.ToDate?.ToString("dd/MM/yyyy")}. This is the Credential for Login  Username {sMSBodyContant.UserEmail} Password {sMSBodyContant.Password}";
                    sMSBodyContant.Signature = "CGWADL";
                    sMSBodyContant.DltTemplateId = "1007171947427641626";
                    break;
                    //case enumQueryEvent.ApplicationApprovedAndRejectedEAC:
                    //    sMSBodyContant.SMSBody = $@"
                    //                       Your Application Number : {sMSBodyContant.ApplicationNumber} has been approved in Expert appraisal committee/Stage II.
                    //                       For more details, login in eNIWARAN  portal
                    //                     ";
                    //    break;
                case enumQueryEvent.IssueHelpDesk:
					sMSBodyContant.SMSBody = $@"Dear {sMSBodyContant.IssueName}, Application No. {sMSBodyContant.ApplicationNumber} for renewal submitted successfully. For details, please login to Portal - CGWA";
					sMSBodyContant.Signature = "CGWADL";
					sMSBodyContant.DltTemplateId = "1007171947427641626";
					break;

            }

            var url = $"{_smsApiSettings.BaseUrl}?username={_smsApiSettings.Username}&pin={_smsApiSettings.Pin}" +
                      $"&mnumber={sMSBodyContant.MobileNo}&signature={sMSBodyContant.Signature}" +
                      $"&dlt_entity_id={sMSBodyContant.DltEntityId}&message={sMSBodyContant.SMSBody}" +
                      $"&dlt_template_id={sMSBodyContant.DltTemplateId}";
            string MesResult = "";
            if (sMSBodyContant.DltEntityId != "" && sMSBodyContant.Signature != "" && sMSBodyContant.DltTemplateId != "")
            {
                MesResult = SendSMSToNo(url);
            }
            return (MesResult, url);
        }
        private string SendSMSToNo(string url)
        {
            try
            {
                ServicePointManager.ServerCertificateValidationCallback += (s, ce, ca, p) => true;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                //string url = "https://smsgw.sms.gov.in/failsafe/HttpLink?username=nocagw.auth&pin=$Gd5Kp%231&message=NOCAP- One Time Password (OTP) is :656598 -CGWA&mnumber=" + MobileNo + "&signature=NOCOTP&dlt_entity_id=1001515520000017409&dlt_template_id=1007161718802381027";
                HttpWebRequest request = WebRequest.CreateHttp(url);
                request.Method = "GET";
                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                {
                    using (Stream responseStream = response.GetResponseStream())
                    {
                        // Get a reader capable of reading the response stream
                        using (StreamReader myStreamReader = new StreamReader(responseStream, Encoding.UTF8))
                        {
                            // Read stream content as string
                            string responseJSON = myStreamReader.ReadToEnd();
                            if (responseJSON == null)
                            {
                                return "";
                            }
                            else
                            {
                                return responseJSON;
                            }

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return ("EXCEPTION: " + ex.Message + " " + ex.InnerException?.ToString());
            }
        }

        #endregion
    }
}
