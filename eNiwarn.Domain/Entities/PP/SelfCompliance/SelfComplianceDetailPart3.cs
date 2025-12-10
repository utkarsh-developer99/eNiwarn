using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.PP.SelfCompliance
{
    public class SelfComplianceDetailPart3
    {
        public Guid SelfCompliancePart3ID { get; set; }
        public Guid SelfComplianceID { get; set; }
        public long AppCode { get; set; }
        public string WaterAudit_isConducted { get; set; } = "Y";
        public bool WaterAudit_isConducted_Part3 { get; set; } = true;
        public IFormFile WaterAudit_ReportFilePath { get; set; }
        public string WaterAudit_ReportFilePath_Part3 { get; set; }
        [Required(ErrorMessage = "This filed is mandatory to fill.")]
        public string WaterAudit_Remarks_Part3 { get; set; }
        public decimal WaterAudit_ReductionPercentage { get; set; }
        public decimal WaterAudit_KLD { get; set; }
        public decimal WaterAudit_KLY { get; set; }
        public bool isActive { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public int ModifiedBy { get; set; }
        public DateTime ModifiedOn { get; set; }
        public int? StateCode { get; set; }
    }
}
