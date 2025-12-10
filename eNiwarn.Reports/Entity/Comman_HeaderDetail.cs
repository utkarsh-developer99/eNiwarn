using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace eNiwarn.Report.Entity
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
        public string Org_FaxNo { get; set; }
        public string Gov_BlogInHindi { get; set; }
        public string Gov_Blog { get; set; }
        public string Org_Url { get; set; }
        public string Marquee_Message { get; set; }
        public string IsDemoButtion { get; set; }
        public int Marquee_Validate { get; set; } 

    }
}
