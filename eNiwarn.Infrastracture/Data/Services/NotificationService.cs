using Dapper;
using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.Internal;
using eNiwarn.Infrastructure.Interface.Services;
using eNiwarn.Infrastructure.Utility.ConnectionFactory;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using eNiwarn.Infrastructure.Interface;
using eNiwarn.Domain.Entities.Notifier;
using Newtonsoft.Json;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Infrastructure.Data.DataAccess;

namespace eNiwarn.Infrastructure.Data.Services
{
    public class NotificationService : INotificationService
    {
        private readonly DapperApplicationContext _dapperApplicationContext;
        private readonly IMailLogRepository _mailLogRepository;
        private readonly IConfiguration _configuration;
        public NotificationService(DapperApplicationContext dapperApplicationContext, IConfiguration configuration, IMailLogRepository mailLogRepository)
        {
            _dapperApplicationContext = dapperApplicationContext;
            _configuration = configuration;
            _mailLogRepository = mailLogRepository;
        }
        public async Task<(int, string)> GenerateRaiseQuerySmsLog()
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var data = await connection.QueryAsync("GenerateRaiseQuerySmsLog", parameters, commandType: CommandType.StoredProcedure);
                    ReturnMessage = parameters.Get<string>("@Message");
                    ReturnValue = parameters.Get<Int32>("@OutputID");
                    connection.Close();
                }
                return (ReturnValue, ReturnMessage);
            }
            catch (Exception ex)
            {
                Console.WriteLine("1 -" + ex.Message + " Inner Excep -" + ex.InnerException);
                return (0, ex.Message + " Inner Excep -" + ex.InnerException);
            }
        }

        public async Task<(List<Domain.Entities.Notifier.Notification>, int, string)> GetRaiseQuerySmsLog()
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            List<Domain.Entities.Notifier.Notification> ListOfData = new List<Domain.Entities.Notifier.Notification>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@Query", "GET_LOGS");
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var data = await connection.QueryAsync("GetRaiseQuerySmsLog", parameters, commandType: CommandType.StoredProcedure);
                    ReturnMessage = parameters.Get<string>("@Message");
                    ReturnValue = parameters.Get<Int32>("@OutputID");
                    connection.Close();
                    if (!data.IsNullOrEmpty())
                    {
                        ListOfData = data.AsEnumerable()
                       .Select(row => new Domain.Entities.Notifier.Notification
                       {
                           Id = row.Id,
                           ApplicationCode = row.ApplicationCode,
                           ApplicationNumber = row.ApplicationNumber,
                           ProjectName = row.ProjectName,
                           PpUserId = row.PpUserId,
                           PpUserEmail = row.PpUserEmail,
                           PpUserMobile = row.PpUserMobile,
                           InUserId = row.InUserId,
                           InUserEmail = row.InUserEmail,
                           InUserMobile = row.InUserMobile,
                           AddDate = row.AddDate,
                           IsSmsSend = row.IsSmsSend,
                           SmsResponse = row.SmsResponse,
                           IsEmailSend = row.IsEmailSend,
                           EmailResponse = row.EmailResponse,
                           LimitActionId = row.LimitActionId,
                           LimitStageId = row.LimitStageId,
                           RDEmail = row.RDEmail,

                       }).ToList();
                    }
                }
                return (ListOfData, ReturnValue, ReturnMessage);
            }
            catch (Exception ex)
            {
                Console.WriteLine("2 -" + ex.Message + " Inner Excep -" + ex.InnerException);
                return (ListOfData, 0, ex.Message + " Inner Excep -" + ex.InnerException);
            }
        }


        public async Task<(int, string)> SendEmail()
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                List<Notification> CollectData = new List<Notification>();
                List<Domain.Entities.Notifier.Notification> ListOfEmailData = new List<Domain.Entities.Notifier.Notification>();
                var result = await GetRaiseQuerySmsLog();
                ListOfEmailData = result.Item1.ToList();
                ListOfEmailData = ListOfEmailData.Where(x => x.IsEmailSend == null).ToList();
                if (ListOfEmailData.Any())
                {
                    foreach (var item in ListOfEmailData)
                    {
                        EmailAndSMSBodyContant objEmailBodyContant = new EmailAndSMSBodyContant();
                        objEmailBodyContant.ApplicationCode = item.ApplicationCode;
                        objEmailBodyContant.UserID = item.PpUserId;
                        objEmailBodyContant.UserEmail = item.PpUserEmail;
                        objEmailBodyContant.MailBCC = item.RDEmail  + ",bhuneerapp@gmail.com";
                        objEmailBodyContant.MobileNo = item.PpUserMobile;
                        objEmailBodyContant.Name = item.PpUserName;
                        objEmailBodyContant.ApplicationNumber = item.ApplicationNumber;
                        objEmailBodyContant.ProjectName = item.ProjectName;
                        if (item.LimitActionId == 1 && item.LimitStageId == 1)
                        {
                            objEmailBodyContant.QueryEvent = enumQueryEvent.FirstRaiseQueryAlert1;
                        }
                        if (item.LimitActionId == 1 && item.LimitStageId == 2)
                        {
                            objEmailBodyContant.QueryEvent = enumQueryEvent.FirstRaiseQueryAlert2;
                        }
                        if (item.LimitActionId == 1 && item.LimitStageId == 3)
                        {
                            objEmailBodyContant.QueryEvent = enumQueryEvent.FirstRaiseQueryAlert3;
                        }
                        if (item.LimitActionId == 2 && item.LimitStageId == 1)
                        {
                            objEmailBodyContant.QueryEvent = enumQueryEvent.SecondRaiseQueryAlert1;
                        }
                        if (item.LimitActionId == 2 && item.LimitStageId == 2)
                        {
                            objEmailBodyContant.QueryEvent = enumQueryEvent.SecondRaiseQueryAlert2;
                        }

                        var EmailResult = await _mailLogRepository.CreateEmailFormatBy(objEmailBodyContant, null);

                        Notification objND = new Notification();
                        objND.Id = item.Id;
                        objND.ApplicationCode = item.ApplicationCode;
                        objND.IsEmailSend = EmailResult.Item1.IsMailSent;
                        // objND.EmailResponse = EmailResult.Item1.EmailBody;
                        objND.TypeD = "EMAIL";
                        CollectData.Add(objND);
                    }
                    var rData = await UpsertLog(CollectData);
                    ReturnValue = rData.Item1;
                    ReturnMessage = rData.Item2;
                }
                return (ReturnValue, ReturnMessage);
            }
            catch (Exception ex)
            {
                Console.WriteLine("3 -" + ex.Message + " Inner Excep -" + ex.InnerException);
                return (0, ex.Message + " Inner Excep -" + ex.InnerException);
            }
        }

        public async Task<(int, string)> SendSMS()
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                List<Notification> CollectData = new List<Notification>();
                List<Domain.Entities.Notifier.Notification> ListOfSMSData = new List<Domain.Entities.Notifier.Notification>();
                var result = await GetRaiseQuerySmsLog();
                ListOfSMSData = result.Item1.ToList();
                ListOfSMSData = ListOfSMSData.Where(x => x.IsSmsSend == null).ToList();
                if (ListOfSMSData.Any())
                {
                    foreach (var item in ListOfSMSData)
                    {
                        EmailAndSMSBodyContant objEmailBodyContant = new EmailAndSMSBodyContant();
                        objEmailBodyContant.ApplicationCode = item.ApplicationCode;
                        objEmailBodyContant.UserID = item.PpUserId;
                        objEmailBodyContant.UserEmail = item.PpUserEmail;
                        objEmailBodyContant.MailCC = item.InUserEmail;
                        objEmailBodyContant.MobileNo = item.PpUserMobile;
                        objEmailBodyContant.Name = item.PpUserName;
                        objEmailBodyContant.ApplicationNumber = item.ApplicationNumber;
                        objEmailBodyContant.ProjectName = item.ProjectName;

                        objEmailBodyContant.QueryEvent = enumQueryEvent.ApplicationQueryRaise;
                        var SmsResult = await _mailLogRepository.SendSms(objEmailBodyContant);

                        Notification objND = new Notification();
                        objND.Id = item.Id;
                        objND.ApplicationCode = item.ApplicationCode;
                        objND.IsSmsSend = SmsResult.Item1.IsSmsSent;
                        objND.SmsResponse = SmsResult.Item1.SMSBody;
                        objND.TypeD = "SMS";
                        CollectData.Add(objND);
                    }
                    var rData = await UpsertLog(CollectData);
                }
                return (ReturnValue, ReturnMessage);
            }
            catch (Exception ex)
            {
                return (0, ex.Message + " Inner Excep -" + ex.InnerException);
            }
        }

        public async Task<(int, string)> UpsertLog(List<Notification> ListofData)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                string JsonData = JsonConvert.SerializeObject(ListofData);
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@Query", "UPDATE_LOGS");
                    parameters.Add("@JsonData", JsonData);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var data = await connection.QueryAsync("GetRaiseQuerySmsLog", parameters, commandType: CommandType.StoredProcedure);
                    ReturnMessage = parameters.Get<string>("@Message");
                    ReturnValue = parameters.Get<Int32>("@OutputID");
                    connection.Close();
                }
                return (ReturnValue, ReturnMessage);
            }
            catch (Exception ex)
            {
                Console.WriteLine("4 -" + ex.Message + " Inner Excep -" + ex.InnerException);
                return (0, ex.Message + " Inner Exception" + ex.InnerException);
            }

        }
    }
}
