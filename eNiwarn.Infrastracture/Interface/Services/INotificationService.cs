using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using eNiwarn.Domain.Entities.Common;

namespace eNiwarn.Infrastructure.Interface.Services
{
    public interface INotificationService
    {
        public Task<(int, string)> GenerateRaiseQuerySmsLog();
        public Task<(int, string)> SendEmail();
        public Task<(int, string)> SendSMS();
    }
}
