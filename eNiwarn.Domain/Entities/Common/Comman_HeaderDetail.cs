using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Common
{
    public class Comman_HeaderDetail
    {
        public string Gov_NameInHindi { get; set; }
        public string Ministry_NameInHindi { get; set; }
        public string Dep_NameInHindi { get; set; }
        public string Org_NameInHindi { get; set; }
        public string Gov_Name { get; set; }
        public string Ministry_Name { get; set; }
        public string Dep_Name { get; set; }
        public string Org_Name { get; set; }
        public string Org_AddressInHindi { get; set; }
        public string Org_Address { get; set; }
        public string Org_ContactNo { get; set; }
        public string Org_WhatsAppNo { get; set; }

        public string Org_FaxNo { get; set; }
        public string Gov_BlogInHindi { get; set; }
        public string Gov_Blog { get; set; }
        public string Org_Url { get; set; }
        public string Marquee_Message { get; set; }
        public string IsDemoButtion { get; set; }
        public int Marquee_Validate { get; set; }
        public int Marquee_IssueReporting { get; set; }

        public string Marquee_IssueReportingMessage { get; set; }
        public int Marquee_IssueReporting_Int { get; set; }
        public string Marquee_IssueReportingMessageInt { get; set; } 

    }
}
