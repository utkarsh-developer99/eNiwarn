using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.Internal.EAC;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.PP.SelfCompliance
{
    public class ExcessQuantumWDDetail
    {
        public long ID { get; set; }
        public long AppCode { get; set; } 
        
        public string? PeriodFrom { get; set; } 
        public string? PeriodTo { get; set; }
        public decimal ExcessQuantumKLD { get; set; }
        public int NoOfDays { get; set; }
        public string? ListAllData { get; set; }
        public Guid? RaiseQuerySelfInspectionId { get; set; } 
        [Required(ErrorMessage = "Please enter Raise Query Respone.")]
        public string? RaiseQueryResponse { get; set; }



    }

    public class ExcessQuantumWDByAppCode
    {      
        public long AppCode { get; set; }
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime StartDate { get; set; }
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime EndDate { get; set; }
        public decimal? ExcessQuantumKLD { get; set; }
        public int? NoOfDays { get; set; }
        public int? ApplyedValidDays { get; set; }
      
    }
}
