using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Payment
{
    public class DateDetailsForInvoice
    {
        public long ApplicationCode { get; set; }
        public long? RevivalRefAppCode { get; set; }
        public long? RevivalOrignalAppCode { get; set; }
        public DateTime? DateOfSubmission_Import { get; set; }
        public DateTime? DateOfSubmission { get; set; }
        public long? RefAppCode { get; set; }
        public string? RefNOCNumber { get; set; }
        public DateTime? NOC_StartDate { get; set; }
        public DateTime? NOC_EndDate { get; set; }
        public DateTime? DateofRevival { get; set; }
        public DateTime? DateofSubmission_O { get; set; }
        public DateTime? DateOfRejection { get; set; }
        public bool? IsNocapRevival { get; set; }
        public DateTime? DateOfSubmission_SI_O { get; set; }
        public long? RefAppCode_O { get; set; }
        public string? RefNOCNumber_O { get; set; }
        public DateTime? NOC_EndDate_O { get; set; }
        public DateTime? FixedRejectionDate { get; set; }

        public DateTime? DateOfApproval_PendingCharges { get; set; }
        public DateTime? DateOfApproval_SiteInspection { get; set; }
        public DateTime? DateOfCommencement { get; set; }
        public bool? IsApplicableForEC { get; set; }
        public DateTime? EC_EndDate { get; set; }
        public string? ProjectName { get; set; }
        public DateTime? CreatedOn { get; set; }
        public string? AppSubTypeName { get; set; }
        public string? AppTypeDesc { get; set; }
        public DateTime? NOCDateOfIssuance { get; set; }
        public DateTime? ApplicationSubmitByPP { get; set; }

	}
}
