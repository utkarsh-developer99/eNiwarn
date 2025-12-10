using eNiwarn.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Interface
{
    public interface ISmsLogRepository
    {
        Task<(int, string)> SP_UpsertSmsLog(SmsLogs objSLog);
    }
}