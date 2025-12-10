using Dapper;
using eNiwarn.Domain.Entities.Common;
using eNiwarn.Infrastructure.Interface;
using eNiwarn.Infrastructure.Utility.ConnectionFactory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Data.DataAccess
{
    public class SmsService : ISmsLogRepository
    {

        private readonly SmsApiSettings _smsApiSettings;
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly DapperApplicationContext _dapperApplicationContext;

        public SmsService(IOptions<SmsApiSettings> smsApiSettings, IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
        {
            _smsApiSettings = smsApiSettings.Value;
            _httpClient = new HttpClient();
            _configuration = configuration;
            _dapperApplicationContext = dapperApplicationContext;
        }

        public async Task<(string, string)> SendSmsAsync(string mobileNumber, string otp)
        {
            var message = string.Format(_smsApiSettings.MessageTemplate, otp);
            var url = $"{_smsApiSettings.BaseUrl}?username={_smsApiSettings.Username}&pin={_smsApiSettings.Pin}" +
                      $"&mnumber={mobileNumber}&signature={_smsApiSettings.Signature}" +
                      $"&dlt_entity_id={_smsApiSettings.DltEntityId}&message={message}" +
                      $"&dlt_template_id={_smsApiSettings.DltTemplateId}";

            SendSMSToNo(url);

            return ("", url);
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

                            return responseJSON;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return (ex.Message + " " + ex.InnerException?.ToString());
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
    }
}
