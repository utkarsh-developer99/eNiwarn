using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Internal
{
    public class SiteinspecAvailableRebateDetails
    {
        public Guid NOCAP_Available_Rebate_Detail_ID { get; set; }
        public string? DecodeId { get; set; }
        public long ApplicationCode { get; set; }
        public long? UserId { get; set; }
        public long? EO_UserId { get; set; }
        public string? EO_UserName { get; set; }
        public long? Hod_UserId { get; set; }
        public string? HOD_UserName { get; set; }

        public int? ActionId { get; set; }
        public DateTime ActionDate { get; set; }
        public bool isActive { get; set; }
        public string? EO_Remarks { get; set; }
        public string? HOD_Remarks { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? EOSubmittedOn { get; set; }
        public DateTime CreatedOn { get; set; }
        public string? ProjectName { get; set; }
        public string? ApplicationNumber { get; set; }
        public int ApplicationPurposeCode { get; set; }
        public int ApplicationTypeCode { get; set; }
        public string? AppTypeDesc { get; set; }
        public string? AppPurposeDesc { get; set; }
        public int RecommendedForRenewal { get; set; }
        public long? RefAppCode { get; set; }
        public string? RefNOCNumber { get; set; }
        public string? SelfComplianceNOCAPFolderPath { get; set; }

        public bool? IsSubmit  {get;set;}
    }
}
