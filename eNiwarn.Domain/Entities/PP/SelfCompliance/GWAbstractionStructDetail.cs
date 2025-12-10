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
    public class GWAbstractionStructDetail : CommonDateByOn
    {

        public Guid GWAbstractionStructureID { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public Guid WFMID { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public int TypeOfAbstStructCode { get; set; }

        [Required(ErrorMessage = "This field is mandatory to fill.")]
        public IFormFile FileName { get; set; }

        public string PhotoPath { get; set; }
        public decimal Latitute { get; set; }
        public decimal Longitute { get; set; }
        public Guid SelfComplianceID { get; set; }
        public long AppCode { get; set; }
        public int? StructureCount { get; set; }
        public string Mode { get; set; }
        public bool IsDeleted { get; set; }
        public int? StateCode { get; set; }
        public string? TypeOfAbstStructDesc { get; set; }
        public string? MeterID { get; set; }
        public bool IsFinalSubmit { get; set; }
        public int? GWAbstractionStructuresNos { get; set; }
        [Required(ErrorMessage = "This field is mandatory to fill.")]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime ConstructionDate { get; set; }
        public string? Remarks { get; set; }
        public Guid? SelfInspectionID { get; set; }
        public DateTime? InspectionDate { get; set; }
        public int? InspectionBy { get; set; }

        public Guid RaiseQuerySelfInspectionId { get; set; }
        [Required(ErrorMessage = "Please enter Raise Query Respone.")]
        public string? RaiseQueryResponse { get; set; }

        public int? WFMOutletTypeCode { get; set; }
        public bool? WFMInstalled { get; set; }
        public int? WFMInstalledNos { get; set; }

        public decimal? TotalQuantum_Kld { get; set; }



    }
}
