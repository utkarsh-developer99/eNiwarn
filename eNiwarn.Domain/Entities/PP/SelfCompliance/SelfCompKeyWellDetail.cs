using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.PP.SelfCompliance
{
    public class SelfCompKeyWellDetail
    {
        public int Row_No { get; set; }
        public Guid KeyWellDetailID { get; set; }
        public Guid SelfCompliancePart2ID { get; set; }
        public long AppCode { get; set; }
        public int MonitoringStructureTypeID { get; set; }
        public string MonitoringStructureTypeName { get; set; }
        public IFormFile PhotoPathFileKW { get; set; } 
        public string PhotoPath { get; set; }
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public int MonitoringTypeID { get; set; }
        public string MonitoringType { get; set; } 
        public string? DataAttachmentPath { get; set; }
        public IFormFile? InspDataAttachmentFile { get; set; }
        public string? InspectionRemarks { get; set; }
        public Guid? SelfInspectionID { get; set; }
        public int? InspectionBy { get; set; }
        public DateTime? InspectionDate { get; set; }

       
       



    }
}
