using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Common
{
    public class EmailSettings
    {
        public string FromMail { get; set; }
        public string SmtpHostIp { get; set; }
        public int SmtpHostPort { get; set; }
        public string NetworkUserName { get; set; }
        public string NetworkPassword { get; set; }
    }
}
