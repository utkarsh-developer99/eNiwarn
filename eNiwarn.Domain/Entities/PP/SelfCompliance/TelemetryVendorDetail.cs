using eNiwarn.Domain.Entities.Common;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.PP.SelfCompliance
{
    public class TelemetryVendorDetail : CommonDateByOn
    {
        public Guid TelemetryVendorID { get; set; }
        public Guid SelfComplianceID { get; set; }
        public long AppCode { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public string VendorName { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        [DataType(DataType.EmailAddress)]
        [EmailAddress]
        public string VendorEmail { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")] 
        [RegularExpression(@"^\(?([0-9]{3})\)?[-. ]?([0-9]{3})[-. ]?([0-9]{4})$", ErrorMessage = "Entered phone format is not valid.")]
        public string VendorContactNo { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public string TelemetryID { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public string TelemetryPassword { get; set; }
        [Required(ErrorMessage = "This field is mandatory to fill.")]
        [Url]
        public string TelemetryUrl { get; set; }

        public DateTime? ValidFrom { get; set; }
        public DateTime? ValidTo { get; set; }

       
        public string TelemetrySystemInstalled { get; set; }
        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public int? TelementryInstalled { get; set; }
        public string? TelemetryRemarks { get; set; }
        public bool FinalSubmit { get; set; }
        public DateTime? InspectionDate { get; set; }
        public int? InspectionBy { get; set; }
        public Guid? SelfInspectionID { get; set; }
        public bool? IsSubmitedForFinal { get; set; }
        public Guid RaiseQuerySelfInspectionId { get; set; }
        [Required(ErrorMessage = "Please enter Raise Query Respone.")]
        public string? RaiseQueryResponse { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public IFormFile TelFilePdf { get; set; }
        public string? TelFilePdfPath { get; set; }
        public int? StateCode { get; set; }

    }
}
