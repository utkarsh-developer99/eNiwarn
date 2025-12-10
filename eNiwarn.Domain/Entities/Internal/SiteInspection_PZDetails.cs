using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Internal
{
    public class SiteInspection_PZDetails
    {
        public long PZ_ID { get; set; } 
        public long AppCode { get; set; }
        public long SiteInspectionID { get; set; }
        public int? Nos_PZ { get; set; }
        public int? Nos_PZWithDWLR { get; set; }
        public int? Nos_PZWithTelemetry { get; set; }
        public string? NosOfPZ_Remarks { get; set; }
        public string? DecodeId { get; set; } 
        public string? FolderName { get; set; } 
        public string? PhotoPath { get; set; } 
        public IFormFile? FormFile { get; set; } 
        public decimal? Latitude { get; set; } 
        public decimal? Longitude { get; set; } 
        public DateTime? CreatedOn { get; set; } 
    }

    public class SiteInspection_RechargeInsideAndOutsideDetails
    {
        public long SiteInspectionRechareStructureID { get; set; }
        public long AppCode { get; set; }
        public long SiteInspectionID { get; set; }
        public int? NoOfRechargeStructuresInside { get; set; }      
        public int? NoOfRechargeStructuresOutside { get; set; }      
        public int? TypeOfRechargeStructureCode { get; set; }
        public string? RechargeStructureName { get; set; }
        public int? IsStructureMaintained { get; set; }            
        public string? LocationStatusFromPremises { get; set; }
        public string? LocationOfStructure { get; set; }
        public string? RechargeStructureRemarks { get; set; }
        public string? DecodeId { get; set; }
        public string? FolderName { get; set; }
        public string? PhotoPath { get; set; }
        public IFormFile? FormFile { get; set; }       
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
        public DateTime? CreatedOn { get; set; }

      
    }
    //public class SiteInspection_RechargeOutsideDetails
    //{
    //    public long SiteInspectionRechareStructureID  { get; set; }
    //    public long AppCode { get; set; }
    //    public long SiteInspectionID { get; set; }
    //    public int? TypeOfRechargeStructureCode { get; set; }
    //    public int? IsStructureMaintained { get; set; }
    //    public string? LocationOfStructure { get; set; }
    //    public string? LocationStatusFromPremises { get; set; }
    //    public string? RechargeStructureRemarks { get; set; }
    //    public string? DecodeId { get; set; }
    //    public string? FolderName { get; set; }
    //    public string? PhotoPath { get; set; }
    //    public IFormFile? FormFile { get; set; }
    //    public decimal? Latitude { get; set; }
    //    public decimal? Longitude { get; set; }
    //    public DateTime? CreatedOn { get; set; }
    //}
}
