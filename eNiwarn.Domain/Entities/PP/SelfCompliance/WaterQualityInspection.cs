using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.PP.SelfCompliance
{
    public class WaterQualityInspection
    {
        public Guid WaterQualityInspId { get; set; }
        public Guid SelfComplianceID { get; set; }
        public string WQAnalysedByGovString { get; set; }
        public bool WQAnalysedByGov { get; set; }
        public string Remarks { get; set; }
        public int NoOfSample { get; set; }

        public string WQAnalysedByGovString_Mine { get; set; }
        public bool WQAnalysedByGov_Mine { get; set; }
        public string Remarks_Mine { get; set; }
        public int NoOfSample_Mine { get; set; }
        public List<WaterQualityInspDetails> WQID { get; set; }
        public WaterQualityInspection()
        {
            WQID = new List<WaterQualityInspDetails>();
        }
    }
}
