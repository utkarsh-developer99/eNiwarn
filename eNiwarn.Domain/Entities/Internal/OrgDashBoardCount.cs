using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Internal
{
    public class OrgDashBoardCount
    {
        public int? OfficeID { get; set; }
        public int? StateCode { get; set; }
        public int? DistrictCode { get; set; }
        public int? BlockCode { get; set; }
        public int? ApplicationTypeCode { get; set; }
        public int Count_Total { get; set; }
        public int Count_Exempted { get; set; }
        public int Count_Rejected { get; set; }
        public int Count_NOC_Issued { get; set; }
        public int Count_UnderProcess { get; set; }
		public int NOCAP_ChargeCount { get; set; }
        public int Count_SiteInspection { get; set; }
        public int Count_RaiseQuery { get; set; }
        public int? Count_InProcess { get; set; }
        public string? TypeValue { get; set; }
        public string? AppTypeDesc { get; set; }
    }
}
