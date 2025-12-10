using eNiwarn.Domain.Entities.Common;
using eNiwarn.Infrastructure.Data.DataAccess;
using eNiwarn.Infrastructure.Interface;

namespace eNiwarn.Models
{
    public class CheckSms
    {
        private readonly SmsService _smsService;
        private readonly ISmsLogRepository _smsLogRepository;

        public CheckSms(SmsService smsService, ISmsLogRepository smsLogRepository)
        {
            _smsService = smsService;
            _smsLogRepository = smsLogRepository;
        }

        public async Task<(int, string)> SendSms(string mobileNumber, string otp, int UserID)
        {
            string Senturl = "";
            try
            {
                // Send SMS using SmsService
                var (responseBody, url) = await _smsService.SendSmsAsync(mobileNumber, otp);
                Senturl= url;
                // Log SMS sending result
                var smsLog = new SmsLogs
                {
                    UserId = UserID,
                    MobileNumber = mobileNumber,
                    OTP = otp,
                    MessageResponse = responseBody,
                    Url = Senturl,
                    IsSuccess = true, // Assuming success if no exception is thrown
                };

                // Save SMS log to database
                var (logResult, logMessage) = await _smsLogRepository.SP_UpsertSmsLog(smsLog);

                if (logResult == 1)
                {
                    return (1, "SMS sent successfully");
                }
                else
                {
                    return (0, $"Failed to save SMS log: {logMessage}");
                }
            }
            catch (Exception ex)
            {
                // Log SMS sending failure
                var smsLog = new SmsLogs
                {
                    MobileNumber = mobileNumber,
                    OTP = otp,
                    MessageResponse = ex.Message,
                    Url = Senturl,
                    IsSuccess = false,
                };

                // Save SMS log to database
                var (logResult, logMessage) = await _smsLogRepository.SP_UpsertSmsLog(smsLog);

                return (0, $"Failed to send SMS: {ex.Message}");
            }
        }
    }
}
