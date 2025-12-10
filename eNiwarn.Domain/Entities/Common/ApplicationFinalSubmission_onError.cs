using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Common
{
    public class ApplicationFinalSubmission_onError
    {
        public int ApplicationCode { get; set; }
        public int? OfficeID { get; set; }
        public int? WorkflowID { get; set; }
        public int? ToUserId { get; set; }
        public int? StageID { get; set; }
        public string? OfficeName { get; set; }
        public string? QuantamKLD { get; set; }
        public string? StageName { get; set; }
        public string? ToUser { get; set; }

    }
}
