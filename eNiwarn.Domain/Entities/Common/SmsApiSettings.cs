using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Common
{
    public class SmsApiSettings
    {
        public string BaseUrl { get; set; }
        public string Username { get; set; }
        public string Pin { get; set; }
        public string Signature { get; set; }
        public string DltEntityId { get; set; }
        public string DltTemplateId { get; set; }
        public string MessageTemplate { get; set; }
        public SmsApiSettings()
        {
        }
    }

    public class SmsLogs
    {
        public int UserId { get; set; }
        public string MobileNumber { get; set; }
        public string OTP { get; set; }
        public string MessageResponse { get; set; }
        public bool IsSuccess { get; set; }
        public string Url { get; set; }
        public SmsLogs()
        {
        }
    }
}
